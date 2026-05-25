using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;

public interface ISupervisorClient
{
    [Put("/dialers/{id}/status")]
    Task<HttpResponseMessage> ChangeDialerAvailability(int id, bool connected, bool activated);
    [Put("/configuration/callhistorycustomfields")]
    Task<HttpResponseMessage> SetCallHistoryCustomFields(List<CallHistoryCustomField> customFields);
}

public enum CallHistoryCustomFieldSourceTable
{
    Respondent = 0,
    Response = 1,
    CallHistoryLoop = 2
}

public class CallHistoryCustomField
{
    public int Id { get; set; }

    public CallHistoryCustomFieldSourceTable SourceTable { get; set; }

    public string SourceFieldName { get; set; }

    public string DisplayName { get; set; }

    public string Description { get; set; }
    public bool IsActive { get; set; }
}