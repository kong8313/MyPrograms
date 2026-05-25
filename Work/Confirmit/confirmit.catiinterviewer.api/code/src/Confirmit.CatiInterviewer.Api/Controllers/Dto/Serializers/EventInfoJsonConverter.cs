using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.StateData;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers
{
    public class EventInfoJsonConverter : JsonConverter<EventInfo>
    {
        private static readonly Dictionary<MonitoringMessageTypes, Type> EventType2StateType =
            new Dictionary<MonitoringMessageTypes, Type>
            {
                [MonitoringMessageTypes.InterviewStartMessage] = typeof(InterviewStartStateData),
                [MonitoringMessageTypes.InterviewInitialMessage] = typeof(InterviewingInitialStateData),
                [MonitoringMessageTypes.InterviewFinishMessage] = null,
                [MonitoringMessageTypes.InterviewPageBrowserPageCompletedMessage] = typeof(DocumentCompletedStateData),
                [MonitoringMessageTypes.InterviewPageBrowserQuestionSelectedMessage] = typeof(QuestionSelectedStateData),
                [MonitoringMessageTypes.InterviewPageBrowserResponsiveQuestionChangedMessage] = typeof(AnswerEnteredStateData),
                [MonitoringMessageTypes.MonitoringInitialMessage] = typeof(MonitoringInitialStateData),
                [MonitoringMessageTypes.OnABreakDialogShownMessage] = typeof(OnABreakDialogShownInitialStateData),
                [MonitoringMessageTypes.OnABreakDialogClosedMessage] = null,
                [MonitoringMessageTypes.InterviewTerminateDialogCloseMessage] = null,
                [MonitoringMessageTypes.InterviewTerminateDialogShownMessage] = null,
                [MonitoringMessageTypes.InterviewHangupDialogCloseMessage] = null,
                [MonitoringMessageTypes.InterviewHangupDialogShownMessage] = null,
                [MonitoringMessageTypes.AppointmentFormInitialMessage] = typeof(AppointmentInitialStateData),
                [MonitoringMessageTypes.AppointmentFormAppointmentDateChangedMessage] = typeof(DateControlStateData),
                [MonitoringMessageTypes.AppointmentFormInterviewerDateChangedMessage] = typeof(DateControlStateData),
                [MonitoringMessageTypes.AppointmentFormAppointmentTimeChangedMessage] = typeof(TextControlStateData),
                [MonitoringMessageTypes.AppointmentFormExpirationDateChangedMessage] = typeof(DateControlStateData),
                [MonitoringMessageTypes.AppointmentFormExpirationTimeChangedMessage] = typeof(TextControlStateData),
                [MonitoringMessageTypes.AppointmentFormExpireChangedMessage] = typeof(CheckControlStateData),
                [MonitoringMessageTypes.AppointmentFormLogoutChangedMessage] = typeof(CheckControlStateData),
                [MonitoringMessageTypes.AppointmentFormAllowAppointmentsOutsideShiftChangedMessage] = typeof(CheckControlStateData),
                [MonitoringMessageTypes.AppointmentFormCloseMessage] = typeof(AppointmentCloseStateData),
                [MonitoringMessageTypes.AppointmentFormTimezoneChangedMessage] = typeof(TextControlStateData),
                [MonitoringMessageTypes.ShowInformationMessage] = typeof(ShowInformationStateData),
                [MonitoringMessageTypes.PendingBreakMessage] = typeof(PendingBreakStateData),
                [MonitoringMessageTypes.PendingLogoutMessage] = typeof(PendingLogoutStateData),
                [MonitoringMessageTypes.InterviewSelectingStartMessage] = null,
                [MonitoringMessageTypes.InterviewPageBrowserPagePartiallyChangedMessage] = typeof(PagePartiallyChangedStateData),
                [MonitoringMessageTypes.SelectedSurveyLanguageChangedMessage] = typeof(SelectedSurveyLanguageChangedStateData),
                [MonitoringMessageTypes.DialStartMessage] = typeof(DialStartData),
                [MonitoringMessageTypes.HangupMessage] = null,
                [MonitoringMessageTypes.TelephonyCompleteMessage] = typeof(TelephonyResultData),
                [MonitoringMessageTypes.RedialFormInitialMessage] = null,
                [MonitoringMessageTypes.RedialFormDialCalledMessage] = typeof(RedialDialCalledStateData),
                [MonitoringMessageTypes.RedialFormRedialTypeChangedMessage] = typeof(RedialTypeChangedStateData),
                [MonitoringMessageTypes.RedialFormDialNumberChangedMessage] = typeof(RedialNumberChangedStateData),
                [MonitoringMessageTypes.RedialFormTelephonyResultMessage] = typeof(RedialTelephonyResultStateData),
                [MonitoringMessageTypes.RedialFormCloseMessage] = null,
                [MonitoringMessageTypes.InterviewPageBrowserKeyboardInputControlValueChangedMessage] = typeof(TextControlStateData),
                [MonitoringMessageTypes.InterviewPageBrowserProcessKeyboardInputMessage] = typeof(ProcessKeyboardInputStateData),
                [MonitoringMessageTypes.StartPlaybackMessage] = typeof(StartPlaybackData),
                [MonitoringMessageTypes.PauseOrResumePlaybackMessage] = null,
                [MonitoringMessageTypes.StopPlaybackMessage] = null,
                [MonitoringMessageTypes.ResponsiveQuestionScrolled] = typeof(ResponsiveQuestionScrolledData),
                [MonitoringMessageTypes.InfoPage] = typeof(QuestionSelectedStateData),
            };

        public override EventInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var type = (MonitoringMessageTypes)doc.RootElement.GetProperty(@"type").GetInt32();
                int? recordingId = doc.RootElement.TryGetProperty(@"recordingId", out var recording) ? (int?)recording.GetInt32() : null;
                long? monitoringId = doc.RootElement.TryGetProperty(@"monitoringId", out var monitoring) ? (long?)Int64.Parse(monitoring.GetString()) : null;
                DateTime time = doc.RootElement.GetProperty(@"time").GetDateTime();
                var state = doc.RootElement.GetProperty("state").GetRawText();

                var stateType = EventType2StateType[type];
                return new EventInfo
                {
                    Type = type,
                    RecordingId = recordingId,
                    MonitoringId = monitoringId,
                    Time = time,
                    State = stateType == null ? null : (BaseStateData)JsonSerializer.Deserialize(state, stateType, options)
                };
            }
        }

        public override void Write(Utf8JsonWriter writer, EventInfo value, JsonSerializerOptions options)
        {
            var type = value.GetType();
            JsonSerializer.Serialize(writer, value, type, options);
        }
    }
}
