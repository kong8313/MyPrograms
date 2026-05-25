using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IRetryCaller
    {
        Task<TResult> CallAsync<TResult>(Func<Task<TResult>> apiCall, [CallerMemberName] string methodName = "");
    }
}