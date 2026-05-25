using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class SchedulingScriptService
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly ActivityLogService _activityLogService;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly ITimezoneService _timezoneService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ISchedulingScriptQueries _schedulingScriptQueries;
        private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;
        private readonly ToggleSettingsProvider _toggleSettings;
        private readonly SidQueries _sidQueries;

        public SchedulingScriptService(
            CatiDatabaseContext databaseContext,
            ActivityLogService activityLogService,
            ISchedulingScriptQueries schedulingScriptQueries,
            ICallCentersProvider callCentersProvider,
            ITimezoneService timezoneService,
            IUserInfoProvider userInfoProvider,
            SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher,
            ToggleSettingsProvider toggleSettings, SidQueries sidQueries)
        {
            _databaseContext = databaseContext;
            _activityLogService = activityLogService;
            _schedulingScriptQueries = schedulingScriptQueries;
            _callCentersProvider = callCentersProvider;
            _timezoneService = timezoneService;
            _userInfoProvider = userInfoProvider;
            _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
            _toggleSettings = toggleSettings;
            _sidQueries = sidQueries;
        }

        public async Task<BvSchedule> TryGetById(int scheduleId)
        {
            return await _databaseContext.BvSchedule.SingleOrDefaultAsync(x => x.ScheduleId == scheduleId);
        }

        public async Task<int> Create(CreateSchedulingScriptModel model)
        {
            var evt = new CreateScriptEvent(0, model.Name);

            var scheduleId = await _sidQueries.GetNewSid();

            evt.ObjectId = scheduleId;

            var scheduling = new BvSchedule() {
                ScheduleId = scheduleId,
                CreateDate = DateTime.UtcNow,
                ModifyDate = DateTime.UtcNow,
                DesignStateGroupId = model.DesignStateGroupId,
                Name = model.Name,
                XmlUnderDev = model.Xml
            };

            _databaseContext.BvSchedule.Add(scheduling);

            await _databaseContext.SaveChangesAsync();

            await _activityLogService.SaveAsync(evt);
            
            _sqlTableUpdatedMessagePublisher.PublishBvScheduleUpdated(_userInfoProvider.CompanyId);

            return scheduleId;
        }

        public async Task<IReadOnlyCollection<ScheduleError>> GetErrorsByScheduleId(int scheduleId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var bvErrors = await _schedulingScriptQueries.GetErrorsInfoByScheduleId(companyId, scheduleId);

            var errors = bvErrors.Select(ConvertToScheduleError);

            return (await ConvertToLocalTimeZone(errors)).ToList().AsReadOnly();
        }

        public async Task<IEnumerable<SchedulingScript>> GetAll()
        {
            var companyId = _userInfoProvider.CompanyId;
            return await _schedulingScriptQueries.GetAll(companyId);
        }

        public async Task<SchedulingScript> GetSchedule(int scheduleId)
        {
            var companyId = _userInfoProvider.CompanyId;
            var scheduleName = await _schedulingScriptQueries.GetName(companyId, scheduleId);

            return new SchedulingScript { ScheduleId = scheduleId, Name = scheduleName };
        }

        private async Task<IEnumerable<ScheduleError>> ConvertToLocalTimeZone(IEnumerable<ScheduleError> errors)
        {
            var callCenter = await _callCentersProvider.GetCurrent();
            var timezoneId = callCenter.LocalTimezoneId;
            var companyId = _userInfoProvider.CompanyId;
            var timezone = await _timezoneService.GetTimezoneInfo(companyId, timezoneId);

            foreach (var error in errors)
            {
                error.Timestamp = TimeZoneInfo.ConvertTimeFromUtc(error.Timestamp, timezone);
            }

            return errors;
        }

        private ScheduleError ConvertToScheduleError(BvScheduleErrorInfo error)
        {
            return new ScheduleError() {
                ScheduleId = error.ScheduleId,
                ProjectId = error.ProjectId ?? "",
                SurveyName = error.SurveyName ?? "",
                RespondentId = error.InterviewId,
                Timestamp = error.Timestamp,
                TriggeredBy = error.TriggeredBy,
                ExtendedStatus = error.ExtendedStatus,
                Rule = error.RuleNumber,
                Action = error.Action,
                Message = error.Message
            };
        }

        public async Task<List<int>> GetNonEmptyShiftTypeObjectIds(int companyId, int scheduleId)
        {
            var nonEmptyShiftTypeIds = new List<int>();

            var list = await _schedulingScriptQueries.GetShiftList(companyId, scheduleId);

            foreach (var shift in list)
            {
                int shiftTypeId = shift.ShiftTypeID.Value;
                nonEmptyShiftTypeIds.Add(shiftTypeId);
            }

            return nonEmptyShiftTypeIds.Distinct().ToList();
        }

        /// <summary>
        /// Gets shift types for current survey without exclusions and empty shift types.
        /// <param name="companyId"></param>
        /// <param name="scheduleId"></param>
        /// </summary>
        public async Task<List<ShiftTypeItem>> GetShiftTypes(int companyId, int scheduleId)
        {
            var shiftTypes = new List<ShiftTypeItem>();

            var nonEmptyShiftTypeObjectIds = await GetNonEmptyShiftTypeObjectIds(companyId, scheduleId);
            var shiftTypesList = await _schedulingScriptQueries.GetShiftTypeList(companyId, scheduleId);

            foreach (var shiftType in shiftTypesList)
            {
                int shiftId = shiftType.ID.Value;
                string shiftName = shiftType.Name;
                int objectId = shiftType.ObjectID.Value;

                // Don't include exclusions and empty shift types.
                if (shiftId != Int32.MaxValue && nonEmptyShiftTypeObjectIds.Contains(objectId))
                {
                    shiftTypes.Add(new ShiftTypeItem() { Id = shiftId, Name = shiftName });
                }
            }

            return shiftTypes;
        }
    }
}