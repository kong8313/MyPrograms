using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateAppointmentEvent: IActivityLoggableEvent
    {
        public AppointmentInfo Appointment { get; set; }

        public int ActivityEventTypeId => ActivityEventType.InterviewAppointmentSet;
        public string ActivityEventName => ActivityEventNames.AppointmentSet;

        public Dictionary<string, string> GetActivityDetails()
        {
            var details = new Dictionary<string, string>();
            if (Appointment != null)
            {
                details["AppointmentId"] = Appointment.Id.ToString();
                details["AppointmentDateTime"] = Appointment.AppointmentDateTime.ToString("O");
                if (Appointment.TimeZoneId.HasValue)
                {
                    details["TimeZoneId"] = Appointment.TimeZoneId.Value.ToString();
                }
                details["OutsideShift"] = Appointment.OutsideShift.ToString();
            }
            return details;
        }
    }
}
