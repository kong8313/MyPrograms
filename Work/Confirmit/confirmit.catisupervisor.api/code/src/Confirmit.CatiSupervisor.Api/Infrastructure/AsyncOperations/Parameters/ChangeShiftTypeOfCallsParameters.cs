using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using System.Xml.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    [XmlType("Parameters")]
    public class ChangeShiftTypeOfCallsParameters : IAsyncOperationParameters
    {
        public int SurveyId { get; set; }
        public int ShiftTypeID { get; set; }
        public BatchParameters BatchParameters { get; set; }
    }
}
