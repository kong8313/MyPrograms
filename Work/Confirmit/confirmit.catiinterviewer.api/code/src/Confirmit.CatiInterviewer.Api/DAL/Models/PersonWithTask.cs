namespace Confirmit.CatiInterviewer.Api.DAL.Models;

public class PersonWithTask : Person
{
    public DbTask Task { get; set; }
}