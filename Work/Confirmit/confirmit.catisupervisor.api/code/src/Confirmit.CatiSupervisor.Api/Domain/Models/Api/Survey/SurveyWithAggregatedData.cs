using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Enums = Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

public class SurveyWithAggregatedData
{
    public SurveyWithAggregatedData()
    {
    }

    public SurveyWithAggregatedData(BvSurveyWithAggregatedData model)
    {
        Id = model.Sid;
        ProjectId = model.Name;
        Name = model.Description;
        ScheduleId = model.ScheduleId;
        State = (SurveyState)model.State;
        InboundCallBehavior = (InboundSurveyBehavior)model.InboundCallBehavior;
        InternalTransferType = (InternalTransferType)model.InternalTransferType;
        ExternalTransferType = (ExternalTransferType)model.ExternalTransferType;
        DialMode = model.DialMode;

        OpenendReviewEnabled = model.ForceOpnRev == 1;
        TelephoneBlacklistEnabled = model.IsTelephoneBlacklistSupported;
        VoiceRecordingEnabled = model.RecWholeInt == 1;
        ScreenRecordingEnabled = model.InterviewScreenRecording;

        ExtendedStatusGroupId = model.StateGroupId;
        ExtendedStatusGroupName = model.StateGroupName;
        ScheduleName = model.ScheduleName;
        CallDeliveryMode = model.IsRandomCallDeliveryEnabled ? Enums.CallDeliveryMode.Random : Enums.CallDeliveryMode.InOrder;
        SurveyTarget = model.Target;
        HasCatiQuotas = model.IsQuotaInCatiDb == true;

        TotalSampleSize = model.TotalSampleSize;
        FreshSampleInterviewsCount = model.FreshSampleInterviewsCount;
        ScheduledInterviewsCount = model.ScheduledInterviewsCount;
        CompletedInterviewsCount = model.CompletedInterviewsCount;
        ActiveInterviewsCount = model.ActiveInterviewsCount;
        AppointmentInterviewsCount = model.AppointmentInterviewsCount;
        CallGroupsEnabled = model.SurveySchedulingMode == (short)Enums.SurveySchedulingMode.CallGroup;
        SurveyComment = model.Comment;
        IsStateLocked = model.IsStateLocked;
    }

    public int Id { get; set; }
    public string ProjectId { get; set; }
    public string Name { get; set; }
    public int ScheduleId { get; set; }
    public SurveyState State { get; set; }
    public InboundSurveyBehavior InboundCallBehavior { get; set; }
    public InternalTransferType InternalTransferType { get; set; }
    public ExternalTransferType ExternalTransferType { get; set; }
    public int DialMode { get; set; }
    public bool HasCatiQuotas { get; set; }
    public bool OpenendReviewEnabled { get; set; }
    public bool TelephoneBlacklistEnabled { get; set; }
    public bool VoiceRecordingEnabled { get; set; }
    public bool ScreenRecordingEnabled { get; set; }
    public int ExtendedStatusGroupId { get; set; }
    public string ExtendedStatusGroupName { get; set; }
    public string ScheduleName { get; set; }
    public Enums.CallDeliveryMode CallDeliveryMode { get; set; }
    public int? SurveyTarget { get; set; }
    public int TotalSampleSize { get; set; }
    public int FreshSampleInterviewsCount { get; set; }
    public int ScheduledInterviewsCount { get; set; }
    public int CompletedInterviewsCount { get; set; }
    public int ActiveInterviewsCount { get; set; }
    public int AppointmentInterviewsCount { get; set; }
    public bool CallGroupsEnabled { get; set; }
    public string SurveyComment { get; set; }
    public bool IsStateLocked { get; set; }
}