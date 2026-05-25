using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class RecordingController
    {
        public class StartEvent: IEvent { }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State
        {
            public bool Started { get; set; }
            public int Id { get; set; }
        }

        public static State Create(SurveyInfo survey, InterviewInfo interview, int recordingId, IScheduler scheduler)
        {
            return new State
            {
                Started = survey.AutoStartRecording,
                Id = recordingId
            };
        }

        public void Reduce(ConsoleState state, State recording, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    recording.Started = true;
                    break;
            }
        }
    }
}
