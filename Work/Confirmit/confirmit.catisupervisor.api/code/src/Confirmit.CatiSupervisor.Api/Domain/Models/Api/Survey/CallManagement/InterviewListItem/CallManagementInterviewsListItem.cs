using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.NetCore.Cati.Framework.Common;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class CallManagementInterviewsListItem : InterviewsListItem
    {
        [JsonConverter(typeof(EnumNumericConverter))]
        new public DialingMode DialingMode { get; set; }
        [JsonConverter(typeof(EnumNumericConverter))]
        new public CallState? CallState { get; set; }
        [JsonConverter(typeof(EnumNumericConverter))]
        new public ReviewStatus ReviewStatus { get; set; }
    }
}
