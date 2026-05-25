using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Authorization;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]

    public interface IInterviewerApi
    {
        [Post("/consoles/auth")]
        Task<HttpResponseMessage> AuthAsync(AuthData data);
        
        [Post("/consoles/terminate")]
        Task<HttpResponseMessage> LogOutAsync(AuthData data);

        [Post("/consoles/changepassword")]
        Task<HttpResponseMessage> ChangePasswordAsync(ChangePasswordData data);

        [Get("/consoles/current")]
        Task<HttpResponseMessage> GetStateAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/consoles/current/intents/logout")]
        Task<HttpResponseMessage> PutIntentsLogoutAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Delete("/consoles/current/intents/logout")]
        Task<HttpResponseMessage> DeleteIntentsLogoutAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/consoles/current/command")]
        Task PutCommandAsync(string type, string etag, [Body] object body, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/redomenuitems")]
        Task<HttpResponseMessage> GetRedoMenuItemsAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/consoles/current/appointments/current")]
        Task<HttpResponseMessage> PutAppointmentAsync(NewAppointmentData data, bool allowOutsideShift, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/appointments/current")]
        Task<HttpResponseMessage> GetInterviewAppointmentAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/appointments")]
        Task<HttpResponseMessage> GetAllAppointmentListAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/surveyslist")]
        Task<ApiResponse<IEnumerable<SurveysListItem>>> GetSurveysListAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/surveys/{projectId}/interviewlist")]
        Task<ApiResponse<InterviewList>> GetSurveyInterviewsAsync(string projectId, Dictionary<string, string> parameters, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/notifications/console/connection")]
        Task<HttpResponseMessage> PutConnectionStatusAsync(UpdateConnectionStateNotificationData data, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/transfer/externaltargets")]
        Task<HttpResponseMessage> GetExternalTransferTargetsAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/transfer/internaltargets")]
        Task<HttpResponseMessage> GetInternalTransferTargetsAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/chats/onewaymessage")]
        Task<ApiResponse<IEnumerable<ChatMessage>>> GetOneWayMessagesAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/consoles/current/chats/onewaymessage/seen")]
        Task<ApiResponse<int>> MarkOneWayMessagesAsSeenAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/chats")]
        Task<ApiResponse<IEnumerable<ChatPreviewData>>> GetChatsAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Post("/consoles/current/chats")]
        Task<ApiResponse<int>> CreateChatWithSupervisorsAsync(ChatMessageData chat, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Post("/consoles/current/chats/{chatId}/messages")]
        Task<HttpResponseMessage> AddMessageAsync(int chatId, MessageData message, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Get("/consoles/current/chats/{id}")]
        Task<ApiResponse<IEnumerable<ChatMessage>>> GetChatMessagesAsync(int id, int? lastMessageId, [Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);

        [Put("/consoles/client/version")]
        Task<HttpResponseMessage> SetClientVersionAsync([Body(BodySerializationMethod.Serialized)] string version);

        [Get("/timezones")]
        Task<IEnumerable<TimeZoneData>> GetTimezonesAsync();

        [Get("/timezones/time")]
        Task<String> GetTimeInTimezoneAsync(int timezoneId, string dateTime, bool utc = false);
        
        [Get("/consoles/current/recentsurveys")]
        Task<List<SurveyDescription>> GetSurveysWorkedOnAsync([Header(AuthorizedInterviewerRequirementHandler.InterviewerTokenHeaderName)] string token = null);
    }
}