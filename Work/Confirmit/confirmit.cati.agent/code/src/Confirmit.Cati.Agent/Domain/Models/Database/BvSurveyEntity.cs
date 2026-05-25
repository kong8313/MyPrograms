using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.Cati.Agent.Domain.Models.Database;

public class BvSurveyEntity
{
    public int SID { get; set; }
   
    public int Number { get; set; }
    
    public string Name { get; set; }
   
    public string Description { get; set; }
    
    public byte QuotaType { get; set; }
    
    public int State { get; set; }
   
    public int ForceOpnRev { get; set; }
   
    public int StateGroupID { get; set; }
   
    public int RecWholeInt { get; set; }
    
    public bool InterviewScreenRecording { get; set; }
    
    public string CfDbSchemaPath { get; set; }
    
    public string DestinationTableName { get; set; }
    
    public bool? ReplicationStatus { get; set; }
   
    public int ScheduleID { get; set; }
    
    public string DialerParameters { get; set; }
    
    public byte DialMode { get; set; }
    
    public bool IsTelephoneBlacklistSupported { get; set; }
    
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

    public string ProjectId => Name;

    public bool IsWholeInterviewRecordingEnabled => RecWholeInt != 0;

    public DialingMode DialingMode => (DialingMode)DialMode;

    public string LogInfo => $"{Name}({SID})-'{Description}'";

    public InboundSurveyBehavior InboundBehavior
    {
        get => (InboundSurveyBehavior)InboundCallBehavior;

        set => InboundCallBehavior = (byte)value;
    }
}