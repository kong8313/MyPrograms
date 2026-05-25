namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

public class BvSpGetInterviewsEntity
{
    public string ProjectId { get; set; }
    public int? InterviewId { get; set; }
    public string RespondentName { get; set; }
    public string TelephoneNumber { get; set; }
    public string Filters { get; set; }
}