using System;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class InterviewLookupWorkflowController : BaseWorkflowController<InterviewLookupWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState { }

        public class StartEvent : IEvent { }
        public class CanceledEvent : IEvent { }
        public class CompletedEvent : IEvent
        {
            public LookupInterviewInfo Data;

            public CompletedEvent(LookupInterviewInfo data)
            {
                Data = data;
            }
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public InterviewLookupWorkflowController() : base(Common.OperationType.LookupInterviewWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    operation.Operation = GetLookupOperation(state.TaskChoice, state.Telephony).Start(scheduler);
                    break;

                //Selecting interview operation events handling
                case SelectingInterviewOperationController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SelectingInterviewOperationController.CompletedEvent e:
                    operation.Operation = InterviewLookupOperationController.Create(
                        new LookupInterviewSettings()
                        {
                            TaskChoice = TaskChoiceMode.Manual,
                            SurveyId = e.Survey.Id,
                            InterviewId = e.InterviewId,
                            QuotaClusteringEnabled = !string.IsNullOrEmpty(e.Survey.ClusteredQuotaName)
                        }).Start(scheduler);
                    break;

                //NoCalls operation events handling
                case NoCallsOperationController.CanceledEvent _:
                case NoCallsOperationController.CompletedEvent _:
                    if (state.Intents.HasActive())
                        scheduler.Schedule(new CanceledEvent());
                    else
                        operation.Operation = GetLookupOperation(state.TaskChoice, state.Telephony).Start(scheduler);
                    break;

                //LookupInterview operation events handling
                case InterviewLookupOperationController.CompletedEvent e:
                    if (e.Data != null)
                    {
                        scheduler.Schedule(new CompletedEvent(e.Data));
                        break;
                    }

                    if (state.Intents.HasActive())
                    {
                        scheduler.Schedule(new CanceledEvent());
                        break;
                    }

                    if (state.TaskChoice.TaskChoice == TaskChoiceMode.Manual)
                    {
                        scheduler.Schedule(MessageFactory.CreateInterviewAlreadyBeenTakenOrDoesNotExistError());
                        operation.Operation = SelectingInterviewOperationController.Create().Start(scheduler);
                        break;
                    }
                    
                    operation.Operation = NoCallsOperationController.Create().Start(scheduler);
                    break;

                case InterviewLookupOperationController.TelephoneNumberInBlackListWarningEvent _:
                case InterviewLookupOperationController.FailedEvent _:
                    operation.Operation = GetLookupOperation(state.TaskChoice, state.Telephony).Start(scheduler);
                    break;

                //Predictive LookupInterview operation events handling
                case PredictiveLookupInterviewOperationController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case PredictiveLookupInterviewOperationController.CompletedEvent e:
                    scheduler.Schedule(new CompletedEvent(e.Data));
                    break;
                case PredictiveLookupInterviewOperationController.FailedEvent e:
                    var message = MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId);
                    operation.Operation = ErrorOperationController.Create(Incidents.ConfigureTelephony, message).Start(scheduler);
                    break;

            }
        }

        private static IOperationStarter<ConsoleOperationState> GetLookupOperation(TaskChoiceSettings settings, ConsoleTelephonyState state)
        {
            if (state.Dialer != null && state.IsPredictive && settings.TaskChoice == TaskChoiceMode.SurveyAssignment)
            {
                return PredictiveLookupInterviewOperationController.Create();
            }

            switch (settings.TaskChoice)
            {
                case TaskChoiceMode.Manual:
                    return SelectingInterviewOperationController.Create();
                case TaskChoiceMode.Automatic:
                case TaskChoiceMode.SurveyAssignment:
                    return InterviewLookupOperationController.Create(
                        new LookupInterviewSettings()
                        {
                            TaskChoice = settings.TaskChoice,
                            SurveyId = settings.Survey?.Id ?? 0,
                            QuotaClusteringEnabled = !string.IsNullOrEmpty(settings.Survey?.ClusteredQuotaName)
                        });
                default:
                    throw new Exception($"Unexpected TaskChoice: {settings.TaskChoice}");
            }
        }
    }
}
