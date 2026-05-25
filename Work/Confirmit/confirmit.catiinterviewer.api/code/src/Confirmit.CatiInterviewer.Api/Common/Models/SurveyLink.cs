using Confirmit.CatiInterviewer.Api.Common.Enums;

namespace Confirmit.CatiInterviewer.Api.Common.Models
{
    public class SurveyLink
    {
        public SurveyLinkType LinkType { get; set; }
        public string Url { get; set; }
    }
}
