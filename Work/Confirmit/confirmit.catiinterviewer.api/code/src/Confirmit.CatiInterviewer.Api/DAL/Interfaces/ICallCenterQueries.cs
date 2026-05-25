using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ICallCenterQueries
    {
        Task<CallCenterInfo> GetAsync(int companyId, int callCenterId);
    }
}
