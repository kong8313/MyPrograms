using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools
{
    public static class TestConsoleExtensions
    {
        public static async Task<TestConsole> LoginAsync(this Task<TestConsole> self, string stationId = null)
        {
            var c = await self;
            return await c.LoginAsync(stationId);
        }

        public static async Task<TestConsole> LoginAsync(this Task<TestConsole> self, string password, string stationId = null)
        {
            var c = await self;
            return await c.LoginAsync(password, stationId);
        }

        public static async Task<TestConsole> WaitAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.WaitAsync();
        }

        public static async Task<TestConsole> WaitSelectingSurveyAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.WaitSelectingSurveyAsync();
        }

        public static async Task<TestConsole> WaitInterviewAsync(this Task<TestConsole> self, string interviewTag = null)
        {
            var c = await self;
            return await c.WaitInterviewAsync(interviewTag);
        }

        public static async Task<TestConsole> WaitBreakAsync(this Task<TestConsole> self, string breakTag = null)
        {
            var c = await self;
            return await c.WaitBreakAsync(breakTag);
        }

        public static async Task<TestConsole> WaitErrorAsync(this Task<TestConsole> self, string incident = null, string message = null, Action<ErrorOperationData> checker = null)
        {
            var c = await self;
            return await c.WaitErrorAsync(incident, message, checker);
        }

        public static async Task<TestConsole> CheckAsync(this Task<TestConsole> self, Action<ConsoleData> checker)
        {
            var c = await self;
            return await c.CheckAsync(checker);
        }

        public static async Task<TestConsole> CheckOperationAsync<TOperation>(this Task<TestConsole> self, Action<TOperation> checker = null)
        {
            var c = await self;
            return await c.CheckOperationAsync(checker);
        }

        public static async Task<ConsoleData> GetStateAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.GetStateAsync();
        }

        public static async Task<ConsoleState> GetInternalStateAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.GetInternalStateAsync();
        }

        public static async Task<TOperation> GetOperationAsync<TOperation>(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.GetOperationAsync<TOperation>();
        }

        public static async Task<DbTask> GetDbTaskAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.GetDbTaskAsync();
        }

        public static async Task<TestConsole> EnableTelephonyAsync(this Task<TestConsole> self, string extensionNumber = "123")
        {
            var c = await self;
            return await c.EnableTelephonyAsync(extensionNumber);
        }

        public static async Task<TestConsole> DisableTelephonyAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.DisableTelephonyAsync();
        }

        public static async Task<TestConsole> SoftphoneClientLoginResultCommandAsync(this Task<TestConsole> self, bool isSuccess)
        {
            var c = await self;
            return await c.SoftphoneClientLoginResultCommandAsync(isSuccess);
        }

        public static async Task<TestConsole> DialAsync(this Task<TestConsole> self, string phoneNumber, string dialingText = "custom dialing message", int expectedStatusCodeResult = 200)
        {
            var c = await self;
            return await c.DialAsync(phoneNumber, dialingText, expectedStatusCodeResult);
        }

        public static async Task<TestConsole> RedialAsync(this Task<TestConsole> self, string phoneNumber, int expectedStatusCodeResult = 200)
        {
            var c = await self;
            return await c.RedialAsync(phoneNumber, expectedStatusCodeResult);
        }

        public static async Task<TestConsole> HangupAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.HangupAsync();
        }

        public static async Task<TestConsole> ConfirmSubOperationAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.ConfirmSubOperationAsync();
        }

        public static async Task<TestConsole> CompleteInterviewAsync(this Task<TestConsole> self, int its = 13)
        {
            var c = await self;
            return await c.CompleteInterviewAsync(its);
        }

        public static async Task<TestConsole> CommitInterviewStartAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.CommitInterviewStartAsync();
        }

        public static async Task<TestConsole> OpenendReviewAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.OpenendReviewAsync();
        }

        public static async Task<TestConsole> SelectSurveyAsync(this Task<TestConsole> self, string projectId)
        {
            var c = await self;
            return await c.SelectSurveyAsync(projectId);
        }

        public static async Task<TestConsole> SelectInterviewAsync(this Task<TestConsole> self, string projectId, int interviewId)
        {
            var c = await self;
            return await c.SelectInterviewAsync(projectId, interviewId);
        }

        public static async Task<TestConsole> SelectInterviewAsync(this Task<TestConsole> self, string interviewTag)
        {
            var c = await self;
            return await c.SelectInterviewAsync(interviewTag);
        }

        public static async Task<TestConsole> SelectTaskChoiceAsync(this Task<TestConsole> self, TaskChoiceMode taskChoice = TaskChoiceMode.Automatic, int expectedStatusCodeResult = 200)
        {
            var c = await self;
            return await c.SelectTaskChoiceAsync(taskChoice, expectedStatusCodeResult);
        }

        public static async Task<TestConsole> SelectDialTypeAsync(this Task<TestConsole> self, DialType dialType, int expectedStatusCodeResult = 200)
        {
            var c = await self;
            return await c.SelectDialTypeAsync(dialType, expectedStatusCodeResult);
        }

        public static async Task<TestConsole> ReturnFromTaskChoiceAsync(this Task<TestConsole> self, int expectedStatusCodeResult = 200)
        {
            var c = await self;
            return await c.ReturnFromTaskChoiceAsync(expectedStatusCodeResult);
        }

        public static async Task<TestConsole> UpdateSelectTaskChoiceIntentAsync(this Task<TestConsole> self, bool changeTaskChoice)
        {
            var c = await self;
            return await c.UpdateSelectTaskChoiceIntentAsync(changeTaskChoice);
        }

        public static async Task<TestConsole> UpdateBreakIntentAsync(this Task<TestConsole> self, int? breakTypeId)
        {
            var c = await self;
            return await c.UpdateBreakIntentAsync(breakTypeId);
        }

        public static async Task<TestConsole> UpdateBreakIntentAsync(this Task<TestConsole> self, string breakTypeTag)
        {
            var c = await self;
            return await c.UpdateBreakIntentAsync(breakTypeTag);
        }

        public static async Task<TestConsole> SetInterviewLanguageAsync(this Task<TestConsole> self, int languageId)
        {
            var c = await self;
            return await c.SetInterviewLanguageAsync(languageId);
        }

        public static async Task<TestConsole> ConfirmAsync(this Task<TestConsole> self, ConfirmOption option)
        {
            var c = await self;
            return await c.ConfirmAsync(option);
        }

        public static async Task<TestConsole> CreateInterviewAsync(this Task<TestConsole> self, string projectId)
        {
            var c = await self;
            return await c.CreateInterviewAsync(projectId);
        }

        public static async Task<TestConsole> ClearMessageStateAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.ClearMessageStateAsync();
        }

        public static async Task<TestConsole> StartTransferAsync(this Task<TestConsole> self, TransferType type, string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            var c = await self;
            return await c.StartTransferAsync(type, resource, initiator);
        }

        public static async Task<TestConsole> StartInternalColdTransferAsync(this Task<TestConsole> self, string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            var c = await self;
            return await c.StartInternalColdTransferAsync(resource, initiator);
        }

        public static async Task<TestConsole> StartInternalWarmTransferAsync(this Task<TestConsole> self, string resource, TransferInitiator initiator = TransferInitiator.Manual)
        {
            var c = await self;
            return await c.StartInternalWarmTransferAsync(resource, initiator);
        }

        public static async Task<TestConsole> StartExternalColdTransferAsync(this Task<TestConsole> self, string externalNumber, TransferInitiator initiator = TransferInitiator.Manual)
        {
            var c = await self;
            return await c.StartExternalColdTransferAsync(externalNumber, initiator);
        }

        public static async Task<TestConsole> StartExternalWarmTransferAsync(this Task<TestConsole> self, string externalNumber, TransferInitiator initiator = TransferInitiator.Manual)
        {
            var c = await self;
            return await c.StartExternalWarmTransferAsync(externalNumber, initiator);
        }

        public static async Task<TestConsole> CancelTransferAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.CancelTransferAsync();
        }

        public static async Task<TestConsole> CompleteTransferAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.CompleteTransferAsync();
        }

        public static async Task<TestConsole> ConfigureTransferAsync(this Task<TestConsole> self, ConnectionState connectionState)
        {
            var c = await self;
            return await c.ConfigureTransferAsync(connectionState);
        }

        public static async Task<TestConsole> StartRecordingAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.StartRecordingAsync();
        }

        public static async Task<TestConsole> StartPlaybackAsync(this Task<TestConsole> self, string soundFileName, bool isTriggeredAutomatically)
        {
            var c = await self;
            return await c.StartPlaybackAsync(soundFileName, isTriggeredAutomatically);
        }

        public static async Task<TestConsole> StopPlaybackAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.StopPlaybackAsync();
        }

        public static async Task<TestConsole> PauseOrResumePlaybackAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.PauseOrResumePlaybackAsync();
        }

        public static async Task<TestConsole> ClearSupervisorMessageAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.ClearSupervisorMessageAsync();
        }

        public static async Task<TestConsole> SetPendingLogoutAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.SetPendingLogoutAsync();
        }

        public static async Task<TestConsole> DeletePendingLogoutAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.DeletePendingLogoutAsync();
        }

        public static async Task<TestConsole> ScheduleCallsAsync(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.ScheduleCallsAsync();
        }

        public static async Task<TestConsole> NotifyAutomaticSurveyChangedAsync(this Task<TestConsole> self, int personId, int newSurveyId)
        {
            var c = await self;
            return await c.NotifyAutomaticSurveyChangedAsync(personId, newSurveyId);
        }

        public static async Task<TestConsole> NotifySupervisorMessageAsync(this Task<TestConsole> self, int[] personIds, string supervisorName, string message)
        {
            var c = await self;
            return await c.NotifySupervisorMessageAsync(personIds, supervisorName, message);
        }

        public static async Task<TestConsole> SaveEventsAsync(this Task<TestConsole> self, EventsBatchData batch)
        {
            var c = await self;
            return await c.SaveEventsAsync(batch);
        }

        public static async Task<TestConsole> UpdateConnectionStatusAsync(this Task<TestConsole> self, int personId, string connectionId, bool connected)
        {
            var c = await self;
            return await c.UpdateConnectionStatusAsync(personId, connectionId, connected);
        }


        public static async Task<TestConsole> WaitAsync<T>(this Task<TestConsole> self)
        {
            var c = await self;
            return await c.WaitAsync<T>();
        }

    }
}
