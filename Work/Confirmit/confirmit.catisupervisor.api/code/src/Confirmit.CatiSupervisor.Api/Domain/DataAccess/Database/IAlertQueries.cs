using System;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface IAlertQueries
    {
        Task<DateTime> GetAlertLastTriggerTimeByCallCenter(int companyId, string type, int callCenterId);
        Task UpdateAlertLastTriggerTime(int companyId, string alertType, int callCenterId);
    }
}
