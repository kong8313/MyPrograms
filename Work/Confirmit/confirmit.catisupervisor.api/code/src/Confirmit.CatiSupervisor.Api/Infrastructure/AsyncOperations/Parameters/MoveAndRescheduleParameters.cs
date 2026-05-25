using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    [XmlType("Parameters")]
    public class MoveAndRescheduleParameters : IAsyncOperationParameters
    {
        public int SurveyId { get; set; }
        public BatchParameters BatchParameters { get; set; }
        public int StateId { get; set; }
        public Appointment AppointmentPrm { get; set; }
    }
}