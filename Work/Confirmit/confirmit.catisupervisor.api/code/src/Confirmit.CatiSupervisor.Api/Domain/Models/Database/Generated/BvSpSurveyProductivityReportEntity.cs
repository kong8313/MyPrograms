namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public class BvSpSurveyProductivityReportEntity
{
    public int? PersonSID { get; set; }
    public string PersonCode { get; set; }
    public string PersonName { get; set; }
    public int SurveySID { get; set; }
    public string SurveyCode { get; set; }
    public string SurveyName { get; set; }
    public short? StateID { get; set; }
    public string StateName { get; set; }
    public int? InterviewCount { get; set; }
    public int? TotalInterviewCount { get; set; }
    public int? InterviewTime { get; set; }
    public decimal InterviewTimePercentage { get; set; }
}