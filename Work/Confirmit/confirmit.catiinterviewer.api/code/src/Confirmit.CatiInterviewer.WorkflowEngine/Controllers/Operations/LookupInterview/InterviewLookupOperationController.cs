using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview
{
    public class InterviewLookupOperationController : BaseOperationController<InterviewLookupOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState { }
        public class StartEvent : IEvent
        {
            public LookupInterviewSettings LookupInterviewSettings { get; }

            public StartEvent(LookupInterviewSettings lookupInterviewSettings)
            {
                LookupInterviewSettings = lookupInterviewSettings;
            }
        }
        public class CompletedEvent : IActivityLoggableEvent
        {
            public LookupInterviewInfo Data;

            public CompletedEvent(LookupInterviewInfo data)
            {
                Data = data;
            }

            public int ActivityEventTypeId => ActivityEventType.InterviewLookupPerformed;
            public string ActivityEventName => ActivityEventNames.InterviewLookupPerformed;

            public Dictionary<string, string> GetActivityDetails()
            {
                return new Dictionary<string, string>
                {
                    ["TimezoneId"] = Data?.Interview?.TimezoneId.ToString(),
                    ["DialingMode"] = Data?.Interview?.DialingMode.ToString(),
                    ["RespondentName"] = Data?.Interview?.RespondentName ?? string.Empty
                };
            }
        }

        public class TelephoneNumberInBlackListWarningEvent : MessageEvent
        {

        }
        public class FailedEvent : IEvent
        {

        }

        public InterviewLookupOperationController() : base(WorkflowEngine.Common.OperationType.LookupInterview)
        {
        }

        public static OperationStarter<State> Create(LookupInterviewSettings settings)
        {
            return new OperationStarter<State>(new StartEvent(settings));
        }

        public static async Task InterviewLookup(IDispatcher dispatcher, ConsoleState state, LookupInterviewSettings lookupInterviewSettings)
        {
            var lookup = await dispatcher.InterviewService.LookupAsync(state.Person.CompanyId, state.Person.Id, lookupInterviewSettings);

            if (lookup == null)
            {
                await dispatcher.RaiseEventAsync(new CompletedEvent(null));
            }
            else
            {
                var isBlackListEnabledAndTelephoneNumberInBlacklist =
                    await dispatcher.InterviewService.IsBlackListEnabledAndTelephoneNumberInBlacklist(state.Person.CompanyId,
                        lookup.SurveyId, lookup.InterviewId);

                if (isBlackListEnabledAndTelephoneNumberInBlacklist)
                {
                    await dispatcher.InterviewService.SetInterviewStatusToBlackList(state.Person.CompanyId,
                        lookup.SurveyId, lookup.InterviewId);
                    await dispatcher.InterviewService.SetCallStateAsToBeDeleted(state.Person.CompanyId,
                        lookup.SurveyId, lookup.InterviewId);

                    if (lookupInterviewSettings.TaskChoice == TaskChoiceMode.Manual)
                    {
                        await dispatcher.RaiseEventAsync(new TelephoneNumberInBlackListWarningEvent
                        {
                            Message = MessageFactory.CreateTelephoneNumberInBlacklistWarning()
                        });
                    }
                    else
                    {
                        // This will retry interview lookup, so have a delay to manage system load  
                        var delayBeforeNextAttempt = TimeSpan.FromMilliseconds(500);
                        await Task.Delay(delayBeforeNextAttempt);
                        
                        await dispatcher.RaiseEventAsync(new FailedEvent());
                    }

                    return;
                }

                var call = await dispatcher.InterviewService.GetCallAsync(state.Person.CompanyId, lookup.CallId);
                var lookupInterview = await dispatcher.InterviewService.GetLookupInterview(state.Person.CompanyId, call, CallOutcome.NotDefined);
                await dispatcher.RaiseEventAsync(new CompletedEvent(lookupInterview));
            }
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("InterviewLookup", InterviewLookup, state, e.LookupInterviewSettings);
                    break;
            }
        }
    }
}