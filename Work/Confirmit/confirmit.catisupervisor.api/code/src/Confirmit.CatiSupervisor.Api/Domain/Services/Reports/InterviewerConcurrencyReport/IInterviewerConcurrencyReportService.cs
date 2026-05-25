using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports
{
    public interface IInterviewerConcurrencyReportService
    {
        Task<InterviewerConcurrencyReport> BuildReport(DateTime from, DateTime to, bool filterByCallCenter);
    }
}
