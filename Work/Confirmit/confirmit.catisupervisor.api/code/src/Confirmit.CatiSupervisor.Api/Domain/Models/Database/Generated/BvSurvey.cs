using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurvey
{
    public int Sid { get; set; }

    public int Number { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public byte QuotaType { get; set; }

    public int State { get; set; }

    public int ForceOpnRev { get; set; }

    public int StateGroupId { get; set; }

    public int RecWholeInt { get; set; }

    public bool InterviewScreenRecording { get; set; }

    public string CfDbSchemaPath { get; set; }

    public string DestinationTableName { get; set; }

    public bool? ReplicationStatus { get; set; }

    public int ScheduleId { get; set; }

    public string DialerParameters { get; set; }

    public byte DialMode { get; set; }

    public bool IsTelephoneBlacklistSupported { get; set; }

    /// <summary>
    /// Email address to receive emails triggered by scripting errors in an interview.
    /// </summary>
    public string NotificationEmail { get; set; }

    public bool IsRandomCallDeliveryEnabled { get; set; }

    public bool EnforceHttps { get; set; }

    public DateTime? LastTouchTime { get; set; }

    public short SurveySchedulingMode { get; set; }

    public string SurveySqlServerName { get; set; }

    public string ClusteredQuotaName { get; set; }

    public int ClusteredQuotaThreshold { get; set; }

    public int? DialerId { get; set; }

    public int? Target { get; set; }

    public bool IsRespondentsDynamicCreationAllowed { get; set; }

    public byte InternalTransferType { get; set; }

    public byte ExternalTransferType { get; set; }

    public bool IsLiveMonitoringEnabled { get; set; }

    public bool? IsQuotaInCatiDb { get; set; }

    public byte InboundCallBehavior { get; set; }

    public bool DisableClrForFcd { get; set; }

    public string Comment { get; set; }

    public bool IsStateLocked { get; set; }

    public virtual BvAggregateSurvey BvAggregateSurvey { get; set; }

    public virtual BvAggregateSurveyAlertStatus BvAggregateSurveyAlertStatus { get; set; }

    public virtual BvAppointmentCounters BvAppointmentCounters { get; set; }

    public virtual ICollection<BvInboundTelephoneNumber> BvInboundTelephoneNumber { get; set; } = new List<BvInboundTelephoneNumber>();

    public virtual ICollection<BvPerson> BvPerson { get; set; } = new List<BvPerson>();

    public virtual ICollection<BvQuotaBalancing> BvQuotaBalancing { get; set; } = new List<BvQuotaBalancing>();

    public virtual ICollection<BvSearchableFieldsOrdered> BvSearchableFieldsOrdered { get; set; } = new List<BvSearchableFieldsOrdered>();

    public virtual ICollection<BvSurveyQuota> BvSurveyQuota { get; set; } = new List<BvSurveyQuota>();

    public virtual ICollection<BvUserSurveyPermission> BvUserSurveyPermission { get; set; } = new List<BvUserSurveyPermission>();

    public virtual BvSchedule Schedule { get; set; }
}
