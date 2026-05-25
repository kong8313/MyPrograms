namespace Confirmit.CatiInterviewer.Api.Common.Models
{
    public class SurveyLinkParameters
    {
        public int? LanguageId { get; set; }

        public int? RespondentId { get; set; }

        public string RespondentSid { get; set; }

        public int? CatiInterviewerId { get; set; }

        public string DomainOverride { get; set; }

    }
}
