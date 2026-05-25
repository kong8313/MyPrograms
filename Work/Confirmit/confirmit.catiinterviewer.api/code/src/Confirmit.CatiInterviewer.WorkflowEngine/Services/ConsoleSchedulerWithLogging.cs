using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.NetCore.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class ConsoleSchedulerWithLogging : ConsoleScheduler
    {
        private readonly int _companyId;
        private readonly int _personId;
        private readonly LoggingService _loggingService;
        private readonly IServiceProvider _serviceProvider;
        private LoggingContext _loggingContext;
        private Stopwatch _stopwatch;
        private DateTime _startTime;
        private string _events;
        private EventInfo[] _eventInfos;
        private LogLevel _logLevel;
        private List<IEvent> _processedEvents;

        public ConsoleSchedulerWithLogging(int companyId, int personId, LoggingService loggingService,
            ITimeService timeService, IServiceProvider serviceProvider) : base(timeService)
        {
            _companyId = companyId;
            _personId = personId;
            _loggingService = loggingService;
            _serviceProvider = serviceProvider;
        }

        public void BeforeReduceEvents()
        {
            ExecutionTimeLogger.Reset();

            _stopwatch = Stopwatch.StartNew();
            _startTime = TimeService.GetUtcNow();
        }

        public new ConsoleState ReduceEvents(ConsoleState state)
        {
            var prevLoggingContext = LoggingService.ReadLoggingContext(state);

            var messageState = state?.Message;

            var (newState, events) = base.ReduceEvents(state);

            _processedEvents = events;
            _events = string.Join("\r\n", events.Select(EventService.GetName));
            _eventInfos = events.Select(EventService.GetEventInfo).ToArray();

            _logLevel = GetLogLevel(messageState, newState?.Message);

            var newLoggingContext = LoggingService.ReadLoggingContext(newState);

            _loggingContext = LoggingService.CombineLoggingContexts(prevLoggingContext, newLoggingContext);

            _loggingService.AddAccessLogFields(newState);

            return newState;
        }

        public void AfterReduceEvents()
        {
            _stopwatch.Stop();

            var fields = GetCommonLogFields();
            fields = AddInterviewerActivityLogFields(_eventInfos.FirstOrDefault()?.Name, _startTime, _stopwatch,
                fields);

            fields["Events"] = _events;
            fields["Tasks"] = string.Join("\r\n", TaskDescriptions.Select(x => x.Name));

            using (_loggingService.Logger.BeginScope(fields))
            {
                _loggingService.Logger.Log(_logLevel, GetReduceEventsLogMessage(_eventInfos));
            }

            // Log activity events to database
            LogActivityEvents();

            ExecutionTimeLogger.Reset();
        }

        private static string GetReduceEventsLogMessage(EventInfo[] eventInfos)
        {
            var eventNames = eventInfos.Select(x => x.Description).ToArray();

            if (eventNames.Length < 1)
                return "";

            if (eventNames.Length == 1)
                return $"Processing {eventNames[0]}";

            var formattedEvents = eventNames.Skip(1).Select(x => x.Replace("Event.", "")).ToArray();

            if (eventNames[0].EndsWith("." + formattedEvents[0]))
                formattedEvents = formattedEvents.Skip(1).ToArray();

            if (formattedEvents.Length == 0)
                return $"Processing {eventNames[0]}";

            return $"Processing {eventNames[0]} ({string.Join(" -> ", formattedEvents)})";
        }

        protected override async Task BuildTask(IDispatcher dispatcher, TaskDescription taskDescription)
        {
            var stopwatch = Stopwatch.StartNew();
            var startTime = dispatcher.TimeService.GetUtcNow();
            Exception exception = null;

            var fields = GetCommonLogFields();

            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetService<IHttpContextAccessor>();
                
                var confirmitScopeContext = scope.ServiceProvider.GetRequiredService<IConfirmitScopeContext>();
                confirmitScopeContext.ReferrerService = confirmitScopeContext.ApplicationName;
                
                context.HttpContext = new DefaultHttpContext { RequestServices = scope.ServiceProvider };

                using (_loggingService.Logger.BeginScope(fields))
                {
                    try
                    {
                        await base.BuildTask(dispatcher, taskDescription);
                    }
                    catch (Exception ex)
                    {
                        exception = ex;

                        try
                        {
                            await dispatcher.RaiseEventAsync(new MessageEvent()
                            {
                                Message = MessageFactory.CreateUnhandledError(dispatcher.CorrelationId, taskDescription.Name)
                            });
                        }
                        catch (Exception innerEx)
                        {
                            _loggingService.Logger.LogError(innerEx,
                                "Failed to raise MessageEvent after task {TaskName} failed. Original exception: {OriginalException}",
                                taskDescription.Name, ex);
                        }
                    }
                    finally
                    {
                        stopwatch.Stop();
                    }
                }
            }

            var eventTypeName = $"Task.{taskDescription.Name}";
            fields = AddInterviewerActivityLogFields(eventTypeName, startTime, stopwatch, fields);

            if (exception != null)
            {
                fields["Exception"] = exception;
            }

            using (_loggingService.Logger.BeginScope(fields))
            {
                if (exception == null)
                {
                    _loggingService.Logger.Log(LogLevel.Information, $"Executing {eventTypeName}");
                }
                else
                {
                    _loggingService.Logger.Log(LogLevel.Error, $"{eventTypeName} failed: {exception.Message}");
                }
            }

            dispatcher.MetricsService.InternalOperationFinished(_companyId, _loggingContext.CompanyName ?? "Unknown",
                taskDescription.Name, stopwatch.Elapsed);
        }

        private Dictionary<string, object> GetCommonLogFields()
        {
            var fields = new Dictionary<string, object> {
                { "CompanyId", _companyId },
                { "InterviewerSid", _personId }
            };

            if (!string.IsNullOrEmpty(_loggingContext.CompanyName))
            {
                fields["CompanyName"] = _loggingContext.CompanyName;
            }

            if (!string.IsNullOrEmpty(_loggingContext.InterviewerName))
            {
                fields["InterviewerName"] = _loggingContext.InterviewerName;
            }

            if (_loggingContext.SurveySid != null)
            {
                fields["SurveySid"] = _loggingContext.SurveySid;
            }

            if (_loggingContext.ProjectId != null)
            {
                fields["ProjectId"] = _loggingContext.ProjectId;
            }

            if (_loggingContext.InterviewId != null)
            {
                fields["InterviewId"] = _loggingContext.InterviewId;
                fields["RespondentId"] = _loggingContext.InterviewId.ToString();
            }

            if (_loggingContext.PhoneNumber != null)
            {
                fields["PhoneNumber"] = _loggingContext.PhoneNumber;
            }

            if (_loggingContext.DialerId != null)
            {
                fields["DialerId"] = _loggingContext.DialerId;
            }

            return fields;
        }

        private static Dictionary<string, object> AddInterviewerActivityLogFields(string eventTypeName,
            DateTime startTime,
            Stopwatch stopwatch, Dictionary<string, object> currentFields)
        {
            currentFields["ActivityType"] = "Interviewer";
            currentFields["ActivityName"] = eventTypeName;
            currentFields["EventTypeName"] = eventTypeName;
            currentFields["StartTime"] = startTime;
            currentFields["FinishTime"] = startTime.AddMilliseconds(stopwatch.ElapsedMilliseconds);
            currentFields["Duration"] = stopwatch.ElapsedMilliseconds;

            var timings = ExecutionTimeLogger.GetCurrentTimings();
            if (timings != null)
            {
                currentFields["Timings"] = timings;
            }

            return currentFields;
        }

        private LogLevel GetLogLevel(Message prevMessage, Message newMessage)
        {
            if (newMessage == null || newMessage.Equals(prevMessage))
                return LogLevel.Information;

            if (newMessage.Parameters!=null && newMessage.Parameters.TryGetValue("code", out var dialerErrorCode))
            {
                if (DialerErrorCodeSeverityProvider.IsWarningErrorCode(dialerErrorCode))
                {
                    return LogLevel.Warning;
                }
            }

            return newMessage.Severity.ConvertToLogLevel();
        }

        private void LogActivityEvents()
        {
            if (_processedEvents == null || _processedEvents.Count == 0)
            {
                return;
            }

            // Get IActivityLogger from service provider
            var activityLogger = _serviceProvider.GetService<IActivityLogger>();
            if (activityLogger == null)
            {
                return;
            }

            var finishTime = _startTime.AddMilliseconds(_stopwatch.ElapsedMilliseconds);

            foreach (var evt in _processedEvents)
            {
                if (evt is IActivityLoggableEvent activityEvent)
                {
                    var details = activityEvent.GetActivityDetails();
                    var interviewId = _loggingContext.InterviewId;

                    // If event details contain InterviewId, use that instead of logging context
                    if (details != null && details.TryGetValue("InterviewId", out var interviewIdStr) && int.TryParse(interviewIdStr, out var parsedInterviewId))
                    {
                        interviewId = parsedInterviewId;
                    }

                    activityLogger.LogActivity(
                        activityEvent.ActivityEventTypeId,
                        activityEvent.ActivityEventName,
                        _companyId,
                        _personId,
                        _startTime,
                        finishTime,
                        (int)_stopwatch.ElapsedMilliseconds,
                        _loggingContext.SurveySid,
                        _loggingContext.ProjectId,
                        _loggingContext.PhoneNumber,
                        interviewId,
                        details);
                }
            }
        }
    }
}

