using System.Xml.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    [XmlType("Parameters")]
    public class ConfigureClusteredQuotaParameters : IAsyncOperationParameters
    {
        public int SurveyId { get; set; }
        public string QuotaName { get; set; }
        public int LiveThreshold { get; set; }
    }
}