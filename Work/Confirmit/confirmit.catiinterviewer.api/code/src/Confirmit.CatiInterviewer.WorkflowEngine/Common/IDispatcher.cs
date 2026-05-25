using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Encryption;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface IDispatcher
    {
        int CompanyId { get; }
        int PersonId { get; }
        string CorrelationId { get; }
        IPersonService PersonService { get; }
        ISurveyService SurveyService { get; }
        IDialerService DialerService { get; }
        IInterviewService InterviewService { get; }
        IConfigurationService ConfigurationService { get; }
        ITimeService TimeService { get; }
        ITimezoneService TimezoneService { get; }
        IHistoryService HistoryService { get; }
        IInterviewingMetricsService MetricsService { get; }
        IRecordingService RecordingService { get; }
        Task<ConsoleState> GetAsync();
        Task RaiseEventAsync(IEvent evt);
        ITelephonyService TelephonyService { get; }
        ICallCenterService CallCenterService { get; }
        IActiveDialService ActiveDialService { get; }
        ILogger Logger { get; }
        ICallTransferService CallTransferService { get; }
        IMachineKeyEncryptor MachineKeyEncryptor { get; }
        IIvrSettingsService IvrSettingsService { get; }
        IIvrVariablesProvider IvrVariablesProvider { get; }
        IVoiceXmlService VoiceXmlService { get; }
    }
}