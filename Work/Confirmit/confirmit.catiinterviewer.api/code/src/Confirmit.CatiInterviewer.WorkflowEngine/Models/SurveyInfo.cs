using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class SurveyInfo
    {
        public int Id { get; set; }
        public string ProjectId { get; set; }
        public long CampaignId { get; set; }
        public string Name { get; set; }
        public int StateGroupId { get; set; }
        public bool AutoStartRecording { get; set; }
        public bool IsRespondentsDynamicCreationAllowed { get; set; }
        public DialingMode DialingMode { get; set; }
        public bool IsWholeInterviewRecordingEnabled { get; set; }
        public SurveyState State { get; set; }
        public InternalTransferType InternalTransferType { get; set; }
        public ExternalTransferType ExternalTransferType { get; set; }
        public string ClusteredQuotaName { get; set; }
        public bool IsLiveMonitoringEnabled { get; set; }
    }
}
