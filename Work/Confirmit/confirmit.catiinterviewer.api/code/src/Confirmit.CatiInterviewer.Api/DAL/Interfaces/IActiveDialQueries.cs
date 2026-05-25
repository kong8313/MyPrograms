using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IActiveDialQueries
    {
        Task<ActiveDial> TryGetById(int companyId, long dialId);
        Task<ActiveDial> TryGetByCallId(int companyId, int callId);
        Task<ActiveDial> TryGetByTransferId(int companyId, string transferId);
        Task<ActiveDial> TryGetByInboundCallId(int companyId, string inboundCallId);
        Task<ActiveDial> Insert(int companyId, ActiveDial activeDial);
        Task Update(int companyId, ActiveDial activeDial);
        Task Delete(int companyId, long id, CallCompleteStatus callCompleteStatus, CallOutcomeData callOutcomeData = null);
        Task CreateInboundDialHistory(int companyId, ActiveDial dial, DialOperationType operation);
    }
}
