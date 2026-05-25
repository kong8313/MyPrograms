using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.SurveyDesign.Model;
using ManagementMultimodeInstance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class SearchableFieldsService
{
    private readonly SearchableFieldsQueries _searchableFieldsQueries;
    private readonly InterviewerSearchableFieldsQueries _interviewerSearchableFieldsQueries;
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;
    private readonly SurveyQuestionService _surveyQuestionService;
    
    private readonly CallManagementSettingsProvider _callManagementSettings;
    private readonly ActivityLogService _activityLogService;
    
    public SearchableFieldsService(
        SearchableFieldsQueries searchableFieldsQueries,
        InterviewerSearchableFieldsQueries interviewerSearchableFieldsQueries,
        ReplicationColumnsQueries replicationColumnsQueries,
        CallManagementSettingsProvider callManagementSettings,
        SurveyQuestionService surveyQuestionService,
        ActivityLogService activityLogService)
    {
        _searchableFieldsQueries = searchableFieldsQueries;
        _interviewerSearchableFieldsQueries = interviewerSearchableFieldsQueries;
        _replicationColumnsQueries = replicationColumnsQueries;
        _callManagementSettings = callManagementSettings;
        _surveyQuestionService = surveyQuestionService;
        _activityLogService = activityLogService;
    }

    public async Task<List<SearchableFieldForSelection>> GetSearchableFields(BvSurvey survey)
    {
        if (survey == null)
            return null;
        
        var bvSearchableFields = await _searchableFieldsQueries.GetBySurveyId(survey.Sid);
        var replicationColumns = await _replicationColumnsQueries.GetBySurveyId(survey.Sid);

        var questions = (await _surveyQuestionService.GetSurveyQuestions(survey, false, CancellationToken.None)).ToList();
        var result = new List<SearchableFieldForSelection>();
        foreach (var column in replicationColumns)
        {
            var fieldInfo = questions.FirstOrDefault(x => x.Id == column.ColumnName);
            if (fieldInfo == null)
                continue; // It improves robustness - if we have a variable that does not exist in survey schema - we do not fail, but just skip it.

            var columnType = ODataFilterConverter.GetSearchTypeFromDataType((SqlDataType)column.ColumnType);

            var field = new SearchableFieldForSelection {
                TableId = column.TableId,
                ColumnId = column.ColumnId,
                Name = column.ColumnName,
                IsSelected = bvSearchableFields.Exists(x => x.TableId == column.TableId && x.ColumnId == column.ColumnId),
                Type = fieldInfo.Type.ToString(),
                IsNumeric = columnType == VariableTypes.Integer || columnType == VariableTypes.Decimal
            };
            result.Add(field);
        }

        return result;
    }
    public async Task<List<SelectedSearchableField>> GetSelectedSearchableFields(BvSurvey survey)
    {
        if (survey == null)
            return null;

        var bvSearchableFields = await _searchableFieldsQueries.GetBySurveyId(survey.Sid);
        var replicationColumns = await _replicationColumnsQueries.GetBySurveyId(survey.Sid);

        var questions = (await _surveyQuestionService.GetSurveyQuestions(survey, false, CancellationToken.None)).ToList();
        var result = new List<SelectedSearchableField>();
        foreach (var column in replicationColumns)
        {
            var fieldInfo = questions.FirstOrDefault(x => x.Id == column.ColumnName);
            if (fieldInfo == null)
                continue;

            var isSelected = bvSearchableFields.Exists(x => x.TableId == column.TableId && x.ColumnId == column.ColumnId);
            if (!isSelected)
                continue;

            var field = new SelectedSearchableField
            {
                Name = column.ColumnName,
                IsSystem = false,
                Type = column.ColumnType
            };
            result.Add(field);
        }
        return result;
    }
    public async Task<List<InterviewerSearchableFieldForSelection>> GetInterviewerSearchableFields(BvSurvey survey)
    {
        if (survey == null)
            return null;
        
        var interviewerSearchableFields = await _interviewerSearchableFieldsQueries.GetBySurveyId(survey.Sid);

        List<SurveyQuestion> questions = null;
        var result = new List<InterviewerSearchableFieldForSelection>();
        foreach (var interviewerSearchableField in interviewerSearchableFields)
        {
            string type;
            if (interviewerSearchableField.IsSystem)
            {
                type = "System";
            }
            else
            {
                questions ??= (await _surveyQuestionService.GetSurveyQuestions(survey, false, CancellationToken.None)).ToList();

                var fieldInfo = questions.FirstOrDefault(x => x.Id == interviewerSearchableField.FieldName);
                type = fieldInfo?.Type.ToString();
            }
             
            var field = new InterviewerSearchableFieldForSelection {
                Name = interviewerSearchableField.FieldName,
                IsSelected = interviewerSearchableField.IsEnabled,
                IsSystem = interviewerSearchableField.IsSystem,
                OrderNumber = interviewerSearchableField.OrderNumber,
                Type = type ?? "Other"
            };
            
            result.Add(field);
        }

        return result;
    }

    public async Task UpdateInterviewerSearchableFields(int companyId, BvSurvey survey, InterviewerSearchableFieldForSelectionUpdateModel[] fields)
    {
        var evt = new UpdateInterviewerSearchableFieldsEvent(survey.Sid, survey.Name, fields);
        
        await _interviewerSearchableFieldsQueries.Update(companyId, survey.Sid, fields);
        
        await _activityLogService.SaveAsync(evt);
    }

    public async Task<bool> UpdateSearchableFields(BvSurvey survey, int companyId, SearchableFieldForSelectionUpdateModel[] parameters)
    {
        var availableFields = await GetSearchableFields(survey);
 
        foreach (var field in availableFields)
        {
            var fieldForSelection = parameters.FirstOrDefault(x => x.Name.Equals(field.Name, StringComparison.OrdinalIgnoreCase));
            if (fieldForSelection != null)
            {
                field.IsSelected = fieldForSelection.IsSelected;
            }
        }

        if (availableFields.Count(x => x.IsSelected) > _callManagementSettings.MaximumConfirmitVariables(companyId))
        {
            return false;
        }

        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await _searchableFieldsQueries.DeleteBySurveyId(companyId, survey.Sid);

            var bvFields = availableFields.Where(x => !x.IsSystem && x.IsSelected).Select(x =>
                new BvSearchableFields {
                    ColumnId = x.ColumnId,
                    TableId = x.TableId,
                    SurveyId = survey.Sid
                }
            ).ToList();
            foreach (var field in bvFields)
            {
                await _searchableFieldsQueries.Add(companyId, field);
            }

            transaction.Complete();
        }

        return true;
    }
}