using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiInterviewer.Api.Controllers;

public class BaseStateController : ControllerBase
{
    protected readonly AuthService _authService;
    protected readonly DispatcherFactory _dispatcherFactory;

    public BaseStateController(
        AuthService authService,
        DispatcherFactory dispatcherFactory)
    {
        _authService = authService;
        _dispatcherFactory = dispatcherFactory;
    }
    
    protected async Task<ConsoleState> GetConsoleState()
    {
        return (ConsoleState)HttpContext.Items["State"] ?? await GetDispatcher().GetAsync();
    }

    protected IDispatcher GetDispatcher()
    {
        var (companyId, personId) = _authService.GetAuthInfoFromHttpContext(HttpContext);

        return _dispatcherFactory.Create(companyId, personId);
    }
}