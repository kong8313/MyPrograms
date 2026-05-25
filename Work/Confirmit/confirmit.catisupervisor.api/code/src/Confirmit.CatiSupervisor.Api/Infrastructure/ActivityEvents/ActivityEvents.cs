using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Microsoft.AspNetCore.Mvc;
using Confirmit.SurveyDesign.Model.Quotas;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents
{
    public class StartSupervisorEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public bool UpdateSurveyPermissions { get; set; }

        public StartSupervisorEvent() : base(ManagementEventCategory.View)
        { }
    }

    
    public class InitUserSurveyPermissionsEventParameters : ManagementActivityEventDetails
    {
        public string[] AllowedSurveys { get; set; }
    }

    public class InitUserSurveyPermissionsEvent : ManagementActivityEvent<InitUserSurveyPermissionsEventParameters>
    {
        public InitUserSurveyPermissionsEvent() : base(ManagementEventCategory.View)
        {
            Details = new InitUserSurveyPermissionsEventParameters();
        }
    }

    
    public class UpdateInterviewerProductivityReportTemplateEventParameters : ManagementActivityEventDetails
    {
        public InterviewerProductivityReportTemplate OldTemplate;
        public InterviewerProductivityReportTemplate NewTemplate;
    }
    public class UpdateInterviewerProductivityReportTemplateEvent : ManagementActivityEvent<UpdateInterviewerProductivityReportTemplateEventParameters>
    {
        public UpdateInterviewerProductivityReportTemplateEvent(InterviewerProductivityReportTemplate oldTemplate) :
            base(ManagementEventCategory.Report)
        {
            Details = new UpdateInterviewerProductivityReportTemplateEventParameters { OldTemplate = oldTemplate };
        }

        public void SetNewTemplate(InterviewerProductivityReportTemplate template)
        {
            ObjectId = template.Id;
            ObjectName = template.Name;
            Details.NewTemplate = template;
        }
    }

    
    public class DeleteInterviewerProductivityReportTemplateEventParameters : ManagementActivityEventDetails
    {
        public InterviewerProductivityReportTemplate DeletedTemplate;
    }
    public class DeleteInterviewerProductivityReportTemplateEvent : ManagementActivityEvent<DeleteInterviewerProductivityReportTemplateEventParameters>
    {
        public DeleteInterviewerProductivityReportTemplateEvent(InterviewerProductivityReportTemplate template) :
            base(ManagementEventCategory.Report)
        {
            ObjectId = template.Id;
            ObjectName = template.Name;
            Details = new DeleteInterviewerProductivityReportTemplateEventParameters { DeletedTemplate = template };
        }
    }

    
    public class CreateInterviewerProductivityReportTemplateEventParameters : ManagementActivityEventDetails
    {
        public InterviewerProductivityReportTemplate AddedTemplate;
    }
    public class CreateInterviewerProductivityReportTemplateEvent : ManagementActivityEvent<CreateInterviewerProductivityReportTemplateEventParameters>
    {
        public CreateInterviewerProductivityReportTemplateEvent() :
            base(ManagementEventCategory.Report)
        {
            Details = new CreateInterviewerProductivityReportTemplateEventParameters();
        }

        public void SetTemplate(InterviewerProductivityReportTemplate template)
        {
            ObjectId = template.Id;
            ObjectName = template.Name;
            Details.AddedTemplate = template;
        }
    }

    
    public class SetDefaultInterviewerProductivityReportTemplateEventParameters : ManagementActivityEventDetails
    {
        public int OldDefaultTemplateId;
        public string OldDefaultTemplateName;
        public int NewDefaultTemplateId;
        public string NewDefaultTemplateName;
    }
    public class SetDefaultInterviewerProductivityReportTemplateEvent : ManagementActivityEvent<SetDefaultInterviewerProductivityReportTemplateEventParameters>
    {
        public SetDefaultInterviewerProductivityReportTemplateEvent() :
            base(ManagementEventCategory.Report)
        {
            Details = new SetDefaultInterviewerProductivityReportTemplateEventParameters();
        }
    }

    public class AddDdiNumberEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public AddDdiNumberEvent(string number) :
            base(ManagementEventCategory.DdiNumber)
        {
            ObjectName = number;
        }
    }

    public class DeleteDdiNumberEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public DeleteDdiNumberEvent(string number) :
            base(ManagementEventCategory.DdiNumber)
        {
            ObjectName = number;
        }
    }
    public class UpdateQuotaBalancingEventParameters : ManagementActivityEventDetails
    {
        public QuotaBalancingConfiguration Data { get; set; }
    }
    public class UpdateQuotaBalancingEvent : ManagementActivityEvent<UpdateQuotaBalancingEventParameters>
    {
        public UpdateQuotaBalancingEvent(int surveyId, string projectId, QuotaBalancingConfiguration data) :
            base(ManagementEventCategory.Quota)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
            Details = new UpdateQuotaBalancingEventParameters { Data = data };
        }
    }
    public class ResetQuotaBalancingEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public ResetQuotaBalancingEvent(int surveyId, string projectId) :
            base(ManagementEventCategory.Quota)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
        }
    }
    public class UpdateSurveyEventParameters : ManagementActivityEventDetails
    {
        public UpdateSurvey Data { get; set; }
    }
    public class UpdateSurveyEvent : ManagementActivityEvent<UpdateSurveyEventParameters>
    {
        public UpdateSurveyEvent(int surveyId, string projectId, UpdateSurvey data) :
            base(ManagementEventCategory.Survey)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
            Details = new UpdateSurveyEventParameters { Data = data };
        }
    }
    
    public class UpdateSurveyDialingModeEventParameters : ManagementActivityEventDetails
    {
        public DialingModeData Data { get; set; }
    }
    public class UpdateSurveyDialingModeEvent : ManagementActivityEvent<UpdateSurveyDialingModeEventParameters>
    {
        public UpdateSurveyDialingModeEvent(int surveyId, string projectId, DialingModeData data) :
            base(ManagementEventCategory.Survey)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
            Details = new UpdateSurveyDialingModeEventParameters { Data = data };
        }
    }
    
    public class UpdateSurveySettingsEventParameters : ManagementActivityEventDetails
    {
        public PatchSurvey Data { get; set; }
    }

    public class UpdateSurveySettingsEvent : ManagementActivityEvent<UpdateSurveySettingsEventParameters>
    {
        public UpdateSurveySettingsEvent(int surveyId, string projectId, PatchSurvey data) :
            base(ManagementEventCategory.Survey)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
            Details = new UpdateSurveySettingsEventParameters { Data = data };
        }
    }

    public class CreateScriptEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public CreateScriptEvent(int scriptSid, string scriptName) :
            base(ManagementEventCategory.SchedulingScript)
        {
            ObjectId = scriptSid;
            ObjectName = scriptName;
        }
    }

    public class RemoveCatiInstanceDatabaseEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public RemoveCatiInstanceDatabaseEvent(int companyId) :
            base(ManagementEventCategory.System)
        {
            ObjectId = companyId;
        }
    }

    
    public class RecordingInterviewRetentionStatusChangeEventParameters : ManagementActivityEventDetails
    {
        public int InterviewId { get; set; }
    }

    
    public class RecordingInterviewRetentionStatusCommentChangeEventParameters : RecordingInterviewRetentionStatusChangeEventParameters
    {
        public string Comment { get; set; }
    }

    public class RecordingInterviewRetentionStatusAddEvent : ManagementActivityEvent<RecordingInterviewRetentionStatusCommentChangeEventParameters>
    {
        public RecordingInterviewRetentionStatusAddEvent(
            int companyId,
            int recordId,
            string comment,
            RecordingRetainedStatus recordingRetainedStatus
            ) : base(ManagementEventCategory.RecordedInterview)
        {
            SurveySid = recordingRetainedStatus.SurveySID;
            ProjectId = recordingRetainedStatus.ProjectId;
            ObjectId = recordId;
            CompanyId = companyId;
            Details = new RecordingInterviewRetentionStatusCommentChangeEventParameters() { Comment = comment, InterviewId = recordingRetainedStatus.InterviewID };
        }
    }

    public class RecordingInterviewRetentionStatusRemoveEvent : ManagementActivityEvent<RecordingInterviewRetentionStatusChangeEventParameters>
    {
        public RecordingInterviewRetentionStatusRemoveEvent(
            int companyId,
            int recordId,
            RecordingRetainedStatus recordingRetainedStatus
            ) : base(ManagementEventCategory.RecordedInterview)
        {
            SurveySid = recordingRetainedStatus.SurveySID;
            ProjectId = recordingRetainedStatus.ProjectId;
            ObjectId = recordId;
            CompanyId = companyId;
            Details = new RecordingInterviewRetentionStatusChangeEventParameters() { InterviewId = recordingRetainedStatus.InterviewID };
        }
    }

    public class RecordingInterviewRetentionStatusCommentChangeEvent : ManagementActivityEvent<RecordingInterviewRetentionStatusCommentChangeEventParameters>
    {
        public RecordingInterviewRetentionStatusCommentChangeEvent(
            int companyId,
            int recordId,
            string comment,
            RecordingRetainedStatus recordingRetainedStatus
            ) : base(ManagementEventCategory.RecordedInterview)
        {
            SurveySid = recordingRetainedStatus.SurveySID;
            ProjectId = recordingRetainedStatus.ProjectId;
            ObjectId = recordId;
            CompanyId = companyId;
            Details = new RecordingInterviewRetentionStatusCommentChangeEventParameters() { Comment = comment, InterviewId = recordingRetainedStatus.InterviewID };
        }
    }
    
    
    public class QuotaCellsStateChangedEventParameters : ManagementActivityEventDetails
    {
        public int ConfirmitQuotaId { get; set; }
        public List<QuotaCellCountersState> QuotaCellsStates { get; set; }
    }
    
    public class QuotaCellsStateChangedEvent : ManagementActivityEvent<QuotaCellsStateChangedEventParameters>
    {
        public QuotaCellsStateChangedEvent(int surveyId, string surveyName, int confirmitQuotaId, List<QuotaCellCountersState> quotaCellsStates):
            base(ManagementEventCategory.Quota)
        {
            ObjectId = surveyId;
            ObjectName = surveyName;
            Details = new QuotaCellsStateChangedEventParameters()
            {
                ConfirmitQuotaId = confirmitQuotaId, 
                QuotaCellsStates = quotaCellsStates
            };
        }
    }
    
    
    public class AddTelephoneNumberToBlacklistViaWsEventParameters : ManagementActivityEventDetails
    {
        public string TelephoneNumber { get; set; }
        public string ProjectId { get; set; }
        public int InterviewId { get; set; }
    }
    
    public class AddTelephoneNumberToBlacklistViaWsEvent : ManagementActivityEvent<AddTelephoneNumberToBlacklistViaWsEventParameters>
    {
        public AddTelephoneNumberToBlacklistViaWsEvent(string number, string projectId, int interviewId):
            base(ManagementEventCategory.Blacklist)
        {
            Details = new AddTelephoneNumberToBlacklistViaWsEventParameters 
            { 
                TelephoneNumber = number,
                ProjectId = projectId,
                InterviewId = interviewId
            };
        }
    }

    public class ClearInterviewerAutomaticSurveyEvent : ManagementActivityEvent<NoManagementParameters>
    {
        public ClearInterviewerAutomaticSurveyEvent(int interviewerSid, string interviewerName) :
            base(ManagementEventCategory.Interviewer)
        {
            ObjectId = interviewerSid;
            ObjectName = interviewerName;
        }
    }
    
    
    public class UpdateQuotaLimitsEventParameters : ManagementActivityEventDetails
    {
        public int QuotaId { get; set; }
        public string QuotaName { get; set; }
        public int[] RowIds { get; set; }
        public int[] Limits { get; set; }
    }
    
    public class UpdateQuotaLimitsEvent : ManagementActivityEvent<UpdateQuotaLimitsEventParameters>
    {
        public UpdateQuotaLimitsEvent(
            int surveySid,
            string projectId,
            int quotaId,
            string quotaName,
            IEnumerable<int> rowIds,
            IEnumerable<int> limits):
            base(ManagementEventCategory.Quota)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new UpdateQuotaLimitsEventParameters { QuotaId = quotaId, QuotaName = quotaName, RowIds = rowIds.ToArray(), Limits = limits.ToArray()};
        }
    }

    
    public class ChangeSurveyAssignmentsEventParameters : ManagementActivityEventDetails
    {
        public List<int> PersonOrGroupIds { get; set; }
    }

    public class AddSurveyAssignmentsEvent : ManagementActivityEvent<ChangeSurveyAssignmentsEventParameters>
    {
        public AddSurveyAssignmentsEvent(
            int surveySid,
            string projectId,
            List<int> personOrGroupIds) :
            base(ManagementEventCategory.Assignment)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new ChangeSurveyAssignmentsEventParameters { PersonOrGroupIds = personOrGroupIds };
        }
    }
    public class RemoveSurveyAssignmentsEvent : ManagementActivityEvent<ChangeSurveyAssignmentsEventParameters>
    {
        public RemoveSurveyAssignmentsEvent(
            int surveySid,
            string projectId,
            List<int> personOrGroupIds) :
            base(ManagementEventCategory.Assignment)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new ChangeSurveyAssignmentsEventParameters { PersonOrGroupIds = personOrGroupIds };
        }
    }
    public class RemoveAssignmentFromSurveyCallsEvent : ManagementActivityEvent<ChangeSurveyAssignmentsEventParameters>
    {
        public RemoveAssignmentFromSurveyCallsEvent(
            int surveySid,
            string projectId,
            List<int> personOrGroupIds) :
            base(ManagementEventCategory.Assignment)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new ChangeSurveyAssignmentsEventParameters { PersonOrGroupIds = personOrGroupIds };
        }
    }
    public class ClearAssignmentsEvent : ManagementActivityEvent<ChangeSurveyAssignmentsEventParameters>
    {
        public ClearAssignmentsEvent(
            int surveySid,
            string projectId,
            List<int> personOrGroupIds) :
            base(ManagementEventCategory.Assignment)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new ChangeSurveyAssignmentsEventParameters { PersonOrGroupIds = personOrGroupIds };
        }
    }
    
    
    public class UpdateQuotaBalancingPriorityEventParameters : ManagementActivityEventDetails
    {
        public int QuotaId { get; set; }
        public string QuotaName { get; set; }
        public int[] RowIds { get; set; }
        public QuotaLimitPriority[] BalancingPriority { get; set; }
    }
    
    public class UpdateQuotaBalancingPriorityEvent : ManagementActivityEvent<UpdateQuotaBalancingPriorityEventParameters>
    {
        public UpdateQuotaBalancingPriorityEvent(
            int surveySid,
            string projectId,
            int quotaId,
            string quotaName,
            IEnumerable<int> rowIds,
            IEnumerable<QuotaLimitPriority> balancingPriority):
            base(ManagementEventCategory.Quota)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new UpdateQuotaBalancingPriorityEventParameters { QuotaId = quotaId, QuotaName = quotaName, RowIds = rowIds.ToArray(), BalancingPriority = balancingPriority.ToArray()};
        }
    }

    
    public class UpdateInterviewerSearchableFieldsEventParameters : ManagementActivityEventDetails
    {
        public InterviewerSearchableFieldForSelectionUpdateModel[] SearchableFields { get; set; }
    }
    
    public class UpdateInterviewerSearchableFieldsEvent : ManagementActivityEvent<UpdateInterviewerSearchableFieldsEventParameters>
    {
        public UpdateInterviewerSearchableFieldsEvent(
            int surveyId,
            string projectId,
            IEnumerable<InterviewerSearchableFieldForSelectionUpdateModel> searchableFields):
            base(ManagementEventCategory.Survey)
        {
            SurveySid = surveyId;
            ProjectId = projectId;
            Details = new UpdateInterviewerSearchableFieldsEventParameters { SearchableFields = searchableFields.ToArray()};
        }
    }
    
    public class UpdateQuotaDisableCellFlagsEventParameters : ManagementActivityEventDetails
    {
        public int QuotaId { get; set; }
        public string QuotaName { get; set; }
        public int[] RowIds { get; set; }
        public bool NewDisableFlag { get; set; }
    }
    
    public class CloseQuotaCellsEvent : ManagementActivityEvent<UpdateQuotaDisableCellFlagsEventParameters>
    {
        public CloseQuotaCellsEvent(
            int surveySid,
            string projectId,
            int quotaId,
            string quotaName,
            IEnumerable<int> rowIds):
            base(ManagementEventCategory.Quota)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new UpdateQuotaDisableCellFlagsEventParameters { QuotaId = quotaId, QuotaName = quotaName, RowIds = rowIds.ToArray(), NewDisableFlag = true };
        }
    }
    
    public class OpenQuotaCellsEvent : ManagementActivityEvent<UpdateQuotaDisableCellFlagsEventParameters>
    {
        public OpenQuotaCellsEvent(
            int surveySid,
            string projectId,
            int quotaId,
            string quotaName,
            IEnumerable<int> rowIds):
            base(ManagementEventCategory.Quota)
        {
            ObjectId = surveySid;
            ObjectName = projectId;
            Details = new UpdateQuotaDisableCellFlagsEventParameters { QuotaId = quotaId, QuotaName = quotaName, RowIds = rowIds.ToArray(), NewDisableFlag = false };
        }
    }
}
