using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IPersonSessionHistoryQueries
    {
        Task<int> InsertStartSessionAsync(int companyId, int callCenterId, int interviewerId, DialType dialType, string interviewerName);
        Task InsertStopSessionAsync(int sessionId);
        Task<int> GetLogonTime(int companyId, DateTime startDate, DateTime endDate, int personId);
    }
}