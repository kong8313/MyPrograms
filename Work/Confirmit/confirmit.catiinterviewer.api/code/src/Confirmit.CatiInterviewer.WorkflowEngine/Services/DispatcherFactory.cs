using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Encryption;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class DispatcherFactory
    {
        private readonly IPersonService _personService;
        private readonly IDialerService _dialerService;
        private readonly ISurveyService _surveyService;
        private readonly IInterviewService _interviewService;
        private readonly IConfigurationService _configurationService;
        private readonly IConsoleStateReducer _consoleStateReducer;
        private readonly ITaskExecutor _taskExecutor;
        private readonly ITimeService _timeService;
        private readonly ITimezoneService _timezoneService;
        private readonly IHistoryService _historyService;
        private readonly IRecordingService _recordingService;
        private readonly IConfirmitScopeContext _confirmitScopeContext;
        private readonly LoggingService _loggingService;
        private readonly ITelephonyService _telephonyService;
        private readonly ICallCenterService _callCenterService;
        private readonly IServiceProvider _serviceProvider;
        private readonly ICallTransferService _callTransferService;
        private readonly IInterviewingMetricsService _metricsService;
        private readonly IMachineKeyEncryptor _machineKeyEncryptor;
        private readonly IIvrSettingsService _ivrSettingsService;
        private readonly IVoiceXmlService _voiceXmlService;
        private readonly IIvrVariablesProvider _ivrVariablesProvider;

        public DispatcherFactory(IPersonService personService,
            IDialerService dialerService,
            ISurveyService surveyService,
            IInterviewService interviewService,
            IConfigurationService configurationService,
            IConsoleStateReducer consoleStateReducer,
            ITaskExecutor taskExecutor,
            ITimeService timeService,
            ITimezoneService timezoneService,
            IHistoryService historyService,
            IRecordingService recordingService,
            ILogger<DispatcherFactory> logger,
            IHttpContextAccessor httpContextAccessor,
            IConfirmitScopeContext confirmitScopeContext,
            ITelephonyService telephonyService,
            ICallCenterService callCenterService,
            IServiceProvider serviceProvider, 
            ICallTransferService callTransferService,
            IInterviewingMetricsService metricsService, 
            IVoiceXmlService voiceXmlService, 
            IMachineKeyEncryptor machineKeyEncryptor, 
            IIvrSettingsService ivrSettingsService,
            IIvrVariablesProvider ivrVariablesProvider)
        {
            _personService = personService;
            _dialerService = dialerService;
            _surveyService = surveyService;
            _interviewService = interviewService;
            _configurationService = configurationService;
            _consoleStateReducer = consoleStateReducer;
            _taskExecutor = taskExecutor;
            _timeService = timeService;
            _timezoneService = timezoneService;
            _historyService = historyService;
            _recordingService = recordingService;
            _confirmitScopeContext = confirmitScopeContext;
            _telephonyService = telephonyService;
            _callCenterService = callCenterService;
            _serviceProvider = serviceProvider;
            _callTransferService = callTransferService;
            _metricsService = metricsService;
            _voiceXmlService = voiceXmlService;
            _machineKeyEncryptor = machineKeyEncryptor;
            _ivrSettingsService = ivrSettingsService;
            _ivrVariablesProvider = ivrVariablesProvider;
            _loggingService = new LoggingService(logger, httpContextAccessor);
        }

        public IDispatcher Create(int companyId, int personId)
        {
            var activeDialService = (IActiveDialService)_serviceProvider.GetService(typeof(IActiveDialService));
            return new ConsoleDispatcher(companyId, personId, _confirmitScopeContext, _personService,
                _dialerService, _surveyService, _recordingService, _interviewService, _configurationService,
                _consoleStateReducer, _taskExecutor, _timeService, _timezoneService, _historyService,
                _loggingService, _telephonyService, _callCenterService, activeDialService, _callTransferService, 
                _metricsService, _serviceProvider, _machineKeyEncryptor, _ivrSettingsService, _voiceXmlService, _ivrVariablesProvider);
        }
    }
}
