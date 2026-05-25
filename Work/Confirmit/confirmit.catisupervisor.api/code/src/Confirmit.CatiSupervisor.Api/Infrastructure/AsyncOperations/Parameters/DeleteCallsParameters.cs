using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

[XmlType("Parameters")]
public class DeleteCallsParameters : IAsyncOperationParameters
{
    public int SurveyId{ get; set; }
    public int? NewITS { get; set; }
    public BatchParameters BatchParameters{ get; set; }
}