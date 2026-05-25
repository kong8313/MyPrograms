using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.Services;

public class IvrService : IIvrService
{
    private readonly IToggleSettingsProvider _toggleSettingsProvider;
    
    private readonly DispatcherFactory _dispatcherFactory;
    private readonly IPersonQueries _personQueries;
    private readonly ICompanyNameProvider  _companyNameProvider;
    private readonly IDialerQueries _dialerQueries;
    private readonly ITaskExecutor _taskExecutor;
    
    public IvrService(IToggleSettingsProvider toggleSettingsProvider, IPersonService personService, DispatcherFactory dispatcherFactory, ICompanyNameProvider companyNameProvider, ITaskExecutor taskExecutor, IDialerQueries dialerQueries, IPersonQueries personQueries)
    {
        _toggleSettingsProvider = toggleSettingsProvider;
        _dispatcherFactory = dispatcherFactory;
        _companyNameProvider = companyNameProvider;
        _taskExecutor = taskExecutor;
        _dialerQueries = dialerQueries;
        _personQueries = personQueries;
    }
    
    public async Task ExecutePeriodicalWork(int companyId)
    {
        if (!_toggleSettingsProvider.IsIvrEnabled(companyId) || !_toggleSettingsProvider.IvrThread(companyId))
        {
            return;
        }
        
        var hasActiveDialer =
            (await _dialerQueries.GetAllAsync(companyId)).Any(x => x.IsActive && x.DialerOperationalStateNotification);
        
        var companyName = _companyNameProvider.Get(companyId);
        var notLockedIvrAgents = await _personQueries.GetPersonsWithTasksByType(companyId, companyName, AgentType.IvrAgent, false);
        foreach (var ivrAgent in notLockedIvrAgents)
        {
            _taskExecutor.Execute($"ManageIvrAgentLifecycle", async () =>
            {
                try
                {
                    await ManageIvrAgentLifecycle(companyId, ivrAgent, ivrAgent.Task, hasActiveDialer);
                }
                catch (Exception ex)
                {
                    Trace.TraceError(
                        "Error processing IVR agent '{0}' (Name: '{1}'): Exception: {2}",
                        ivrAgent.Id, ivrAgent.Name, ex);
                }
            });
        }
    }

    private async Task ManageIvrAgentLifecycle(int companyId, Person person, DbTask task, bool hasActiveDialer)
    {
        var dispatcher = _dispatcherFactory.Create(companyId, person.Id);
        
        if (!hasActiveDialer && IsPersonLoggedIn(task))
        {
            await dispatcher.PersonService.TerminateSession(companyId, person.Id);
            return;
        }

        if (!hasActiveDialer)
        {
            return;
        }

        if (!IsPersonLoggedIn(task))
        {
            await LoginIvrAgent(person, task, dispatcher);
        } else if (!IsPersonLoggedInToDialer(task))
        {
            await dispatcher.RaiseEventAsync(new LoginIvrToDialerEvent());
        } else if (!await dispatcher.DialerService.IsDialerInitializedAndAvailable(companyId, task.DialerId))
        {
            await dispatcher.PersonService.TerminateSession(companyId, person.Id);
        }
    }
    
    private static bool IsPersonLoggedIn(DbTask task)
    {
        return task != null && task.StatusLogout != (int)LoginState.NOT_LOGGED_IN;
    }
    
    private bool IsPersonLoggedInToDialer(DbTask task)
    {
        return IsPersonLoggedIn(task) && task.LoggedInToDialerState != (int)(LoginState.NOT_LOGGED_IN);
    }
    
    private async Task LoginIvrAgent(Person person, DbTask task, IDispatcher dispatcher)
    {
        var settings = await dispatcher.ConfigurationService.GetSettings(dispatcher.CompanyId);
        await dispatcher.RaiseEventAsync(new LoginEvent(person, "", "ivr01", "", settings));
    }
}