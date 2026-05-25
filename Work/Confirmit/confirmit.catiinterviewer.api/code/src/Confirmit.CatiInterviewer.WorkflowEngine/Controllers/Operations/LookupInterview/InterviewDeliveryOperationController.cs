using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview
{
    public class InterviewDeliveryOperationController: BaseOperationController<InterviewDeliveryOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
        }

        public InterviewDeliveryOperationController() : base(OperationType.DeliveryInterview)
        {
        }

        public class StartEvent : IEvent
        {
            public LookupInterviewInfo Data { get; set; }
            public StartEvent(LookupInterviewInfo data)
            {
                Data = data;
            }
        }

        public class CompletedEvent : IEvent
        {
            public DeliveredInterviewInfo Data { get; set; }

            public CompletedEvent(DeliveredInterviewInfo data)
            {
                Data = data;
            }
        }

        public static OperationStarter<State> Create(LookupInterviewInfo data)
        {
            return new OperationStarter<State>(new StartEvent(data));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("InterviewDelivery", InterviewDelivery, state, e.Data);
                    break;
            }
        }

        private async Task InterviewDelivery(IDispatcher dispatcher, ConsoleState state, LookupInterviewInfo lookup)
        {
            var hasAudio = lookup.Survey.IsWholeInterviewRecordingEnabled && state.Telephony.Dialer != null;
            var data = await dispatcher.InterviewService.GetDeliveredInterview(dispatcher.CompanyId, dispatcher.PersonId, lookup, hasAudio, state.Preferences.InterviewLanguageId, state.Settings.EnforceCatiHostNameForSurveys);
            if (data.ActiveDial != null)
                await dispatcher.ActiveDialService.AttachDial(dispatcher, data.ActiveDial);
            await dispatcher.RaiseEventAsync(new CompletedEvent(data));
        }


    }
}
