using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    [XmlInclude(typeof(FilteredBatchParameters))]
    [XmlInclude(typeof(SelectedBatchParameters))]
    [XmlInclude(typeof(FilteredByClosedQuotaCellBatchParameters))]
    [XmlInclude(typeof(FilteredByOpenedQuotaCellBatchParameters))]
    public abstract class BatchParameters
    {
        public abstract BatchType Type { get; }
    }
}