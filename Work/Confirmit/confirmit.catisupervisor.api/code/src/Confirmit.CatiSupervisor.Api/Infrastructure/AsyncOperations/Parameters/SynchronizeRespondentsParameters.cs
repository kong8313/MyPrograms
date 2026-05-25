using System.Xml.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    [XmlType("Parameters")]
    public class SynchronizeRespondentsParameters : IAsyncOperationParameters
    {
        public int SurveyId { get; set; }
    }
}