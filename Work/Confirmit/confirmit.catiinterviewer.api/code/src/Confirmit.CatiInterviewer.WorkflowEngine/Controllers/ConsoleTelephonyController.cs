using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleTelephonyController : IConsoleStateController
    {

        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case ChangeDialAttachmentEvent e:
                {
                    if (state.Telephony.ActiveDial != null && state.Telephony.ActiveDial.Id != e.ActiveDial?.Id)
                    {
                        state.Telephony.DialHistories.Add(new DialHistory {
                            DialId = state.Telephony.ActiveDial.Id,
                            StartTime = state.Telephony.ActiveDial.ActiveDialStart,
                            FinishTime = scheduler.GetUtcNow(),
                            DialerCallerId = state.Telephony.ActiveDial.DialerCallerId,
                            TelephoneNumber = state.Telephony.ActiveDial.TelephoneNumber,
                            RingTime = state.Telephony.ActiveDial.RingTime ?? 0,
                            CallOutcomeMetadata = state.Telephony.ActiveDial.CallOutcomeMetadata,
                            DialerCallOutcome = state.Telephony.ActiveDial.DialerCallOutcome
                        });

                        state.Telephony.ActiveDial = null;
                    }

                    if (e.ActiveDial != null)
                    {
                        if (state.Telephony.ActiveDial == null)
                        {
                            state.Telephony.ActiveDial = new TaskContext() {
                                Id = e.ActiveDial.Id,
                                ActiveDialStart = scheduler.GetUtcNow()
                            };
                        }

                        state.Telephony.ActiveDial.TransferId = e.ActiveDial.TransferId;
                        state.Telephony.ActiveDial.DialerCallerId = e.ActiveDial.DialerCallerId;
                        state.Telephony.ActiveDial.TelephoneNumber = e.ActiveDial.RespondentTelephoneNumber;
                        state.Telephony.ActiveDial.RingTime = e.ActiveDial.RingTime;
                        state.Telephony.ActiveDial.CallOutcomeMetadata = e.ActiveDial.JsonCallOutcomeMetadata != null ? JsonConvert.DeserializeObject<Dictionary<string, string>>(e.ActiveDial.JsonCallOutcomeMetadata) : null;
                        state.Telephony.ActiveDial.DialerCallOutcome = e.ActiveDial.DialerCallOutcome;
                    }

                    break;
                }

                case ITelephonyErrorEvent e:
                {
                    state.Telephony.Error = e.TelephonyError;
                    break;
                }

                case CompleteInterviewOperationController.CompletedEvent e:
                {
                    state.Telephony.Error = DialerErrorCode.Success;
                    break;
                }
            }
        }
    }
}