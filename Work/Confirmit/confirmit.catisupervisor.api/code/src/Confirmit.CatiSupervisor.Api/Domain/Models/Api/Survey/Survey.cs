using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{
    public enum QuotaType
    {
        Pessimistic = 1,
        Optimistic = 2,
        Adaptable = 3
    }

    public enum InboundSurveyBehavior
    {
        MatchOnly = 0,
        MatchAndCreate = 1,
        CreateOnly = 2
    }

    public enum SurveyState
    {
        Closed = 0,
        Open = 1,
        SoftDeleted = 2
    }

    public enum InternalTransferType
    {
        Off = 0,
        Warm = 1,
        Cold = 2
    }

    public enum ExternalTransferType
    {
        Warm = 1,
        Cold = 2
    }

    public class Survey
    {
        public Survey(BvSurvey model)
        {
            Id = model.Sid;
            ProjectId = model.Name;
            Name = model.Description;
            ScheduleId = model.ScheduleId;
            State = (SurveyState)model.State;
            InboundCallBehavior = (InboundSurveyBehavior)model.InboundCallBehavior;
            InternalTransferType = (InternalTransferType)model.InternalTransferType;
            ExternalTransferType = (ExternalTransferType)model.ExternalTransferType;
        }

        public Survey()
        {
        }

        public int Id { get; set; }
        public string ProjectId { get; set; }
        public string Name { get; set; }
        public int ScheduleId { get; set; }
        public SurveyState State { get; set; }
        public InboundSurveyBehavior InboundCallBehavior { get; set; }
        public InternalTransferType InternalTransferType { get; set; }
        public ExternalTransferType ExternalTransferType { get; set; }
    }

    public class UpdateSurvey
    {
        public InboundSurveyBehavior InboundCallBehavior { get; set; }
        public int ScheduleId { get; set; }
        public InternalTransferType? InternalTransferType { get; set; }
        public ExternalTransferType? ExternalTransferType { get; set; }
        public string ClusteredQuotaName { get; set; }
        public int ClusteredQuotaThreshold { get; set; }
    }

    public class PatchSurvey
    {
        public int? ScheduleId { get; set; }
        public int? ExtendedStatusGroupId { get; set; }
        public CallDeliveryMode? CallDeliveryMode { get; set; }
        public int? SurveyTarget { get; set; }
        public bool? IsSurveyTargetChanged { get; set; }
        public bool? CallGroupsEnabled { get; set; }
        public string SurveyComment { get; set; }
    }

    public class DialingModeData
    {
        public DialingMode DialingMode { get; set; }
    }
}