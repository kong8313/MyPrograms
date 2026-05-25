using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class StartLinkedInterviewOperationController : BaseOperationController<StartLinkedInterviewOperationController.State>
    {
        public StartLinkedInterviewOperationController() : base(WorkflowEngine.Common.OperationType.StartLinkedInterview)
        {
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
        }

        public class StartEvent : IEvent
        {
            public CompleteInterviewData PreviousInterviewCompleteData { get; set; }
            public StartEvent(CompleteInterviewData previousInterviewCompleteData)
            {
                PreviousInterviewCompleteData = previousInterviewCompleteData;
            }
        }

        public class CompletedEvent : IEvent
        {
            public DeliveredInterviewInfo Data { get; set; }
            public List<LinkedChainItem> LinkedChain { get; set; }

            public CompletedEvent(DeliveredInterviewInfo data, List<LinkedChainItem> linkedChain)
            {
                Data = data;
                LinkedChain = linkedChain;
            }
        }

        public class FailedEvent : IEvent
        {
            public Message Message { get; set; }

            public FailedEvent(Message message)
            {
                Message = message;
            }
        }
        public static OperationStarter<State> Create(CompleteInterviewData previousInterviewCompleteData)
        {
            return new OperationStarter<State>(new StartEvent(previousInterviewCompleteData));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("StartLinkedInterview", StartLinkedInterview, state, e.PreviousInterviewCompleteData);
                    break;
                case CompletedEvent e:
                    break;
            }
        }

        private static async Task StartLinkedInterview(IDispatcher dispatcher, ConsoleState state, CompleteInterviewData previousCompleteInterviewData)
        {
            var (isLock, call) = await dispatcher.InterviewService.GetCallWithTryLock(state.Person.CompanyId,
                (int)state.Task.LinkedCallId, CallLockMode.TryLockAny, CallMode.Live);

            if (call == null)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(MessageFactory.CreateUnhandledError(dispatcher.CorrelationId, "StartLinkedInterview")));
                return;
            }


            var lookup = await dispatcher.InterviewService.GetLookupInterview(state.Person.CompanyId, call, previousCompleteInterviewData.CallOutcome != CallOutcome.NotDefined ? previousCompleteInterviewData.CallOutcome : CallOutcome.Connected);

            var activeDial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, previousCompleteInterviewData.Call.Id);
            if (activeDial != null)
            {
                var extendedStatus = await dispatcher.SurveyService.GetExtendedStatusAsync(
                    state.Person.CompanyId,
                    previousCompleteInterviewData.Survey.StateGroupId,
                    previousCompleteInterviewData.Its);

                var interviewStatus = InterviewStatus.FromExtendedStatusInfo(extendedStatus);

                await dispatcher.ActiveDialService.SetNextInterview(state.Person.CompanyId, state.Person.Id, lookup.Survey.CampaignId,
                    activeDial, interviewStatus, call);

                //manually update ActiveDialId and DialerId which was updated in Database by stored procedure(which called in SetNextInterview method) but not reloaded from DB
                call.ActiveDialId = activeDial.Id;
                call.DialerId = activeDial.DialerId;
            }

            var hasAudio = lookup.Survey.IsWholeInterviewRecordingEnabled && state.Telephony.Dialer != null;
            var data = await dispatcher.InterviewService.GetDeliveredInterview(dispatcher.CompanyId, dispatcher.PersonId, lookup, hasAudio, state.Preferences.InterviewLanguageId, state.Settings.EnforceCatiHostNameForSurveys);
            data.TelephoneConnection = previousCompleteInterviewData.TelephoneConnection;

            var linkedChain = ProcessLinkedChain(state, lookup, previousCompleteInterviewData.Interview.SurveyId, previousCompleteInterviewData.Interview.InterviewId);

            await dispatcher.RaiseEventAsync(new CompletedEvent(data, linkedChain));
        }

        private static List<LinkedChainItem> ProcessLinkedChain(ConsoleState state, LookupInterviewInfo lookupInterviewInfo, int previousSurveyId, int previousInterviewId)
        {
            var linkedChain = state.Task.LinkedChain;
            if (linkedChain == null || !linkedChain.Any())
            {
                linkedChain = new List<LinkedChainItem>
                    {new LinkedChainItem {Id = 1, SurveyId = previousSurveyId, InterviewId = previousInterviewId}};
            }
            else
            {
                var lastInterview = linkedChain.Last();
                if (lastInterview.SurveyId == lookupInterviewInfo.Survey.Id && lastInterview.InterviewId == lookupInterviewInfo.Interview.InterviewId)
                {
                    linkedChain.Remove(lastInterview);
                }
                else
                {
                    linkedChain.Add(new LinkedChainItem
                    {
                        Id = linkedChain.Max(x => x.Id) + 1,
                        SurveyId = previousSurveyId,
                        InterviewId = previousInterviewId
                    });
                }
            }

            return linkedChain;
        }
    }
}
