using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Encryption;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Common;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    internal class ConsoleDispatcher : IDispatcher
    {
        private readonly IConfirmitScopeContext _scopeContext;
        private readonly IConsoleStateReducer _consoleStateReducer;
        private readonly ITaskExecutor _taskExecutor;
        private readonly LoggingService _loggingService;
        private readonly IServiceProvider _serviceProvider;

        public ConsoleDispatcher(int companyId, int personId,
            IConfirmitScopeContext scopeContext,
            IPersonService personService,
            IDialerService dialerService,
            ISurveyService surveyService,
            IRecordingService recordingService,
            IInterviewService interviewService,
            IConfigurationService configurationService,
            IConsoleStateReducer consoleStateReducer,
            ITaskExecutor taskExecutor,
            ITimeService timeService,
            ITimezoneService timezoneService,
            IHistoryService historyService,
            LoggingService loggingService,
            ITelephonyService telephonyService,
            ICallCenterService callCenterService,
            IActiveDialService activeDialService, 
            ICallTransferService callTransferService,
            IInterviewingMetricsService metricsService,
            IServiceProvider serviceProvider, 
            IMachineKeyEncryptor machineKeyEncryptor, 
            IIvrSettingsService ivrSettingsService, 
            IVoiceXmlService voiceXmlService,
            IIvrVariablesProvider ivrVariablesProvider)
        {
            CompanyId = companyId;
            PersonId = personId;
            RecordingService = recordingService;
            _scopeContext = scopeContext;
            _consoleStateReducer = consoleStateReducer;
            _taskExecutor = taskExecutor;
            TimeService = timeService;
            TimezoneService = timezoneService;
            HistoryService = historyService;
            _loggingService = loggingService;
            TelephonyService = telephonyService;
            PersonService = personService;
            DialerService = dialerService;
            SurveyService = surveyService;
            InterviewService = interviewService;
            ConfigurationService = configurationService;
            CallCenterService = callCenterService;
            ActiveDialService = activeDialService;
            CallTransferService = callTransferService;
            MetricsService = metricsService;
            _serviceProvider = serviceProvider;
            MachineKeyEncryptor = machineKeyEncryptor;
            IvrSettingsService = ivrSettingsService;
            VoiceXmlService = voiceXmlService;
            IvrVariablesProvider = ivrVariablesProvider;
        }

        public int CompanyId { get; }

        public int PersonId { get; }

        public string CorrelationId => _scopeContext.CorrelationId;

        public IPersonService PersonService { get; }

        public IDialerService DialerService { get; }

        public ISurveyService SurveyService { get; }

        public IInterviewService InterviewService { get; }

        public IConfigurationService ConfigurationService { get; }

        public ITimeService TimeService { get; }

        public ITimezoneService TimezoneService { get; }

        public IHistoryService HistoryService { get; }
        
        public IInterviewingMetricsService MetricsService { get; }

        public IRecordingService RecordingService { get; }

        public ITelephonyService TelephonyService { get; }

        public ICallCenterService CallCenterService { get; }

        public IActiveDialService ActiveDialService { get; }

        public ILogger Logger
        {
            get { return _loggingService.Logger; }
        }

        public ICallTransferService CallTransferService { get; }
        public IMachineKeyEncryptor MachineKeyEncryptor { get; }
        public IIvrSettingsService IvrSettingsService { get; }
        public IIvrVariablesProvider IvrVariablesProvider { get; }
        public IVoiceXmlService VoiceXmlService { get; }

        public async Task<ConsoleState> GetAsync()
        {
            var consoleState = await _consoleStateReducer.GetAsync(CompanyId, PersonId);

            _loggingService.AddAccessLogFields(consoleState);

            return consoleState;
        }

        public async Task RaiseEventAsync(IEvent evt)
        {
            var consoleScheduler = new ConsoleSchedulerWithLogging(CompanyId, PersonId, _loggingService, TimeService, _serviceProvider);

            consoleScheduler.Schedule(evt);
            
            consoleScheduler.BeforeReduceEvents();

            await _consoleStateReducer.ReduceAsync(CompanyId, PersonId, consoleScheduler.ReduceEvents);
            
            consoleScheduler.AfterReduceEvents();

            consoleScheduler.RunTasks(_taskExecutor, this);
        }
    }
}