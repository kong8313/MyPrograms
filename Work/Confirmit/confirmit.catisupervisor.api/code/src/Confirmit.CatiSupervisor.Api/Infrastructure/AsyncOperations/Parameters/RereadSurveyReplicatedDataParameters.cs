using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    [XmlType("Parameters")]
    public class RereadSurveyReplicatedDataParameters : IAsyncOperationParameters
    {
        public int SurveyId { get; set; }
        public string Reason { get; set; }
    }
}
