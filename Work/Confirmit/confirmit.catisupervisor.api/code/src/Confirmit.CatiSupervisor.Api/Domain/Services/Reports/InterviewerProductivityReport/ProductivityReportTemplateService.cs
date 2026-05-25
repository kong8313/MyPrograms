using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports
{
    public class ProductivityReportTemplateService : IProductivityReportTemplateService
    {
        private readonly CatiDatabaseContext _context;
        private readonly ActivityLogService _activityLogService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ReportsSettingsProvider _reportsSettingsProvider;

        private static XmlSerializer _serializer = new XmlSerializer(typeof(List<ProductivityReportTemplateColumn>), new XmlRootAttribute("Columns"));

        public ProductivityReportTemplateService (CatiDatabaseContext context, ActivityLogService activityLogService, IUserInfoProvider userInfoProvider, ReportsSettingsProvider reportsSettingsProvider)
        {
            _context = context;
            _activityLogService = activityLogService;
            _userInfoProvider = userInfoProvider;
            _reportsSettingsProvider = reportsSettingsProvider;
        }

        public async Task<InterviewerProductivityReportTemplate> GetSystemTemplate()
        {
            var template = await _context.BvInterviewerProductivityReportTemplate
                .FirstAsync(x => x.AccessType == (byte)InterviewerProductivityReportAccessTypes.ReadOnly);
            return ConvertToProductivityReportTemplate(template);
        }

        public async Task<InterviewerProductivityReportTemplate> GetTemplateWithoutCheck(int id)
        {
            var template = await _context.BvInterviewerProductivityReportTemplate.FirstOrDefaultAsync(x => x.Id == id);
            return ConvertToProductivityReportTemplate(template);
        }

        public async Task<IEnumerable<InterviewerProductivityReportTemplate>> GetTemplatesListForCurrentUser()
        {
            List<BvInterviewerProductivityReportTemplate> templatesList;

            if (_userInfoProvider.IsCatiAdmin)
            {
                templatesList = await _context.BvInterviewerProductivityReportTemplate.ToListAsync();
            }
            else
            {
                templatesList = await _context.BvInterviewerProductivityReportTemplate.Where(x =>
                    x.AccessType != (int)InterviewerProductivityReportAccessTypes.Personal ||
                    x.CreatorLogin == _userInfoProvider.UserName).ToListAsync();
            }

            return templatesList.Select(x => ConvertToProductivityReportTemplate(x)).ToList();
        }

        public async Task<KeyValuePair<InterviewerProductivityReportTemplateServiceCommandResult, InterviewerProductivityReportTemplate>> GetTemplate(int id)
        {
            var template = await _context.BvInterviewerProductivityReportTemplate.FindAsync(id);

            if (template == null)
            {
                return new KeyValuePair<InterviewerProductivityReportTemplateServiceCommandResult,
                    InterviewerProductivityReportTemplate>(
                    InterviewerProductivityReportTemplateServiceCommandResult.NotFound, null);
            }

            if (template.AccessType == (int)InterviewerProductivityReportAccessTypes.Personal &&
                !IsCurrentUserCreateTemplateOrPros(template))
            {
                return new KeyValuePair<InterviewerProductivityReportTemplateServiceCommandResult,
                    InterviewerProductivityReportTemplate>(
                    InterviewerProductivityReportTemplateServiceCommandResult.Forbidden, null);
            }

            var canAccessTypeBeChanged = IsCurrentUserCreateTemplateOrPros(template)
                                         && !template.IsDefault
                                         && _reportsSettingsProvider.ScheduledInterviewerProductivityReportTemplateId !=
                                         template.Id;

            return new KeyValuePair<InterviewerProductivityReportTemplateServiceCommandResult,
                InterviewerProductivityReportTemplate>(
                InterviewerProductivityReportTemplateServiceCommandResult.Success,
                ConvertToProductivityReportTemplate(template, canAccessTypeBeChanged));
        }

        public async Task<InterviewerProductivityReportTemplateServiceCommandResult> UpdateTemplate(InterviewerProductivityReportTemplate template)
        {
            var templateForUpdateFromDatabase = await _context.BvInterviewerProductivityReportTemplate.FirstOrDefaultAsync(x => x.Id == template.Id);

            //Check if there is no template with id = template.Id
            if (templateForUpdateFromDatabase == null)
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.NotFound;
            }

            //Check if there is read only template
            if (templateForUpdateFromDatabase.AccessType == (int)InterviewerProductivityReportAccessTypes.ReadOnly)
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.Forbidden;
            }

            //Check if there is personal template and current user is a creator or pros
            if (templateForUpdateFromDatabase.AccessType == (int)InterviewerProductivityReportAccessTypes.Personal &&
                !IsCurrentUserCreateTemplateOrPros(templateForUpdateFromDatabase))
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.Forbidden;
            }

            var oldTemplate = ConvertToProductivityReportTemplate(templateForUpdateFromDatabase);
            var updateEvent = new UpdateInterviewerProductivityReportTemplateEvent(oldTemplate);

            templateForUpdateFromDatabase.Name = template.Name;

            //Access type can change only creator and pros users
            if (IsCurrentUserCreateTemplateOrPros(templateForUpdateFromDatabase) &&
                !templateForUpdateFromDatabase.IsDefault && 
                _reportsSettingsProvider.ScheduledInterviewerProductivityReportTemplateId != templateForUpdateFromDatabase.Id)
            {
                templateForUpdateFromDatabase.AccessType = template.AccessType;
            }

            templateForUpdateFromDatabase.LastModified = DateTime.UtcNow;
            templateForUpdateFromDatabase.IsPortrait = template.IsPortrait;
            templateForUpdateFromDatabase.SplitBySurvey = template.SplitBySurvey;
            templateForUpdateFromDatabase.TimeRepresentationType = (int)template.TimeRepresentationType;
            templateForUpdateFromDatabase.IncludeZeroValues = template.IncludeZeroValues;
            templateForUpdateFromDatabase.ShowDialerAttempts = template.ShowDialerAttempts;
            templateForUpdateFromDatabase.IncludeBreakTimeInCalculations = template.IncludeBreakTimeInCalculations;
            templateForUpdateFromDatabase.ColumnData =
                ConvertToBvInterviewerProductivityReportTemplate(template).ColumnData;

            updateEvent.SetNewTemplate(ConvertToProductivityReportTemplate(templateForUpdateFromDatabase));

            _context.BvInterviewerProductivityReportTemplate.Update(templateForUpdateFromDatabase);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                if (IsTemplateNameInUseAlready(e))
                {
                    return InterviewerProductivityReportTemplateServiceCommandResult.Conflict;
                }

                throw;
            }

            await _activityLogService.SaveAsync(updateEvent);

            return InterviewerProductivityReportTemplateServiceCommandResult.Success;
        }

        public async Task<InterviewerProductivityReportTemplateServiceCommandResult> DeleteTemplate(int id)
        {
            var templateToDelete = await _context.BvInterviewerProductivityReportTemplate.FindAsync(id);

            if (templateToDelete == null)
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.NotFound;
            }

            if (templateToDelete.AccessType == (int)InterviewerProductivityReportAccessTypes.ReadOnly)
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.Forbidden;
            }

            if (templateToDelete.AccessType == (int)InterviewerProductivityReportAccessTypes.Personal && !IsCurrentUserCreateTemplateOrPros(templateToDelete))
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.Forbidden;
            }

            var deleteEvent = new DeleteInterviewerProductivityReportTemplateEvent(
                ConvertToProductivityReportTemplate(templateToDelete));
            
            _context.BvInterviewerProductivityReportTemplate.Remove(templateToDelete);

            if (_reportsSettingsProvider.ScheduledInterviewerProductivityReportTemplateId == id)
            {
                return InterviewerProductivityReportTemplateServiceCommandResult.Locked;
            }

            await _context.SaveChangesAsync();

            await _activityLogService.SaveAsync(deleteEvent);

            return InterviewerProductivityReportTemplateServiceCommandResult.Success;
        }

        public async Task<(InterviewerProductivityReportTemplateServiceCommandResult, InterviewerProductivityReportTemplate)> CreateTemplate(InterviewerProductivityReportTemplate template)
        {
            var createEvent = new CreateInterviewerProductivityReportTemplateEvent();

            var date = DateTime.UtcNow;
            template.DateCreated = date;
            template.LastModified = date;
            template.CreatorLogin = _userInfoProvider.UserName;
            template.CreatorName = _userInfoProvider.FullName;
            template.IsDefault = false;

            var newTemplate = await _context.BvInterviewerProductivityReportTemplate.AddAsync(ConvertToBvInterviewerProductivityReportTemplate(template));

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                if (IsTemplateNameInUseAlready(e))
                {
                    return (InterviewerProductivityReportTemplateServiceCommandResult.Conflict, null);
                }

                throw;
            }

            var newProductivityReportTemplate = ConvertToProductivityReportTemplate(newTemplate.Entity);
            createEvent.SetTemplate(newProductivityReportTemplate);
            await _activityLogService.SaveAsync(createEvent);

            return (InterviewerProductivityReportTemplateServiceCommandResult.Success, newProductivityReportTemplate);
        }

        public async Task<InterviewerProductivityReportTemplateServiceCommandResult> SetTemplateAsDefault(int id)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                var newDefault = await _context.BvInterviewerProductivityReportTemplate.FindAsync(id);

                if (newDefault == null)
                {
                    return InterviewerProductivityReportTemplateServiceCommandResult.NotFound;
                }

                if (newDefault.AccessType == (int)InterviewerProductivityReportAccessTypes.Personal)
                {
                    return InterviewerProductivityReportTemplateServiceCommandResult.Forbidden;
                }

                var oldDefault = await _context.BvInterviewerProductivityReportTemplate.FirstOrDefaultAsync(x => x.IsDefault);

                var setDefaultEvent = new SetDefaultInterviewerProductivityReportTemplateEvent();

                if (oldDefault != null)
                {
                    if (oldDefault.Id == newDefault.Id)
                    {
                        return InterviewerProductivityReportTemplateServiceCommandResult.Success;
                    }

                    oldDefault.IsDefault = false;
                    _context.BvInterviewerProductivityReportTemplate.Update(oldDefault);

                    setDefaultEvent.Details.OldDefaultTemplateId = oldDefault.Id;
                    setDefaultEvent.Details.OldDefaultTemplateName = oldDefault.Name;

                    await _context.SaveChangesAsync();
                }

                newDefault.IsDefault = true;
                _context.BvInterviewerProductivityReportTemplate.Update(newDefault);
                await _context.SaveChangesAsync();

                setDefaultEvent.Details.NewDefaultTemplateId = newDefault.Id;
                setDefaultEvent.Details.NewDefaultTemplateName = newDefault.Name;
                await _activityLogService.SaveAsync(setDefaultEvent);

                transaction.Commit();
            }

            return InterviewerProductivityReportTemplateServiceCommandResult.Success;
        }

        public static InterviewerProductivityReportTemplate ConvertToProductivityReportTemplate(BvInterviewerProductivityReportTemplate bvTemplate, bool canAccessTypeBeChanged = true)
        {
            var stringReader = new StringReader(bvTemplate.ColumnData);
            return new InterviewerProductivityReportTemplate
            {
                Id = bvTemplate.Id,
                Name = bvTemplate.Name,
                CreatorName = bvTemplate.CreatorName,
                CreatorLogin = bvTemplate.CreatorLogin,
                DateCreated = bvTemplate.DateCreated,
                AccessType = bvTemplate.AccessType,
                IncludeBreakTimeInCalculations = bvTemplate.IncludeBreakTimeInCalculations,
                IncludeZeroValues = bvTemplate.IncludeZeroValues,
                IsDefault = bvTemplate.IsDefault,
                IsPortrait = bvTemplate.IsPortrait,
                LastModified = bvTemplate.LastModified,
                ShowDialerAttempts = bvTemplate.ShowDialerAttempts,
                Columns = (List<ProductivityReportTemplateColumn>)_serializer.Deserialize(stringReader),
                CanAccessTypeBeChanged = canAccessTypeBeChanged,
                SplitBySurvey = bvTemplate.SplitBySurvey,
                TimeRepresentationType = (TimeRepresentationType)bvTemplate.TimeRepresentationType
            };
        }
        public static BvInterviewerProductivityReportTemplate ConvertToBvInterviewerProductivityReportTemplate(InterviewerProductivityReportTemplate template)
        {
            var textWriter = new StringWriter();
            _serializer.Serialize(textWriter, template.Columns);

            return new BvInterviewerProductivityReportTemplate
            {
                Id = template.Id,
                Name = template.Name,
                DateCreated = template.DateCreated,
                CreatorName = template.CreatorName,
                CreatorLogin = template.CreatorLogin,
                AccessType = template.AccessType,
                IncludeBreakTimeInCalculations = template.IncludeBreakTimeInCalculations,
                IncludeZeroValues = template.IncludeZeroValues,
                IsDefault = template.IsDefault,
                IsPortrait = template.IsPortrait,
                LastModified = template.LastModified,
                ShowDialerAttempts = template.ShowDialerAttempts,
                ColumnData = textWriter.ToString(),
                SplitBySurvey = template.SplitBySurvey,
                TimeRepresentationType = (int)template.TimeRepresentationType
            };
        }

        //This method check if user is a creator of template or pros user
        public bool IsCurrentUserCreateTemplateOrPros(BvInterviewerProductivityReportTemplate bvTemplate)
        {
            return bvTemplate.CreatorLogin == _userInfoProvider.UserName || _userInfoProvider.IsCatiAdmin;
        }

        private bool IsTemplateNameInUseAlready(Exception e)
        {
            //SqlException: Violation of UNIQUE KEY constraint
            var uniqueKeyConstraintExceptionNumber = 2627;
            return e.InnerException != null && (e.InnerException as SqlException)?.Number == uniqueKeyConstraintExceptionNumber;
        }
    }
}