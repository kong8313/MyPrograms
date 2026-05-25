using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

[XmlType("Parameters")]
public class EnableCallsParameters : IAsyncOperationParameters
{
    public int SurveyId{ get; set; }
    public BatchParameters BatchParameters{ get; set; }
    public bool EnablingState { get; set; }
    public bool IsFcdOperation { get; set; }
}