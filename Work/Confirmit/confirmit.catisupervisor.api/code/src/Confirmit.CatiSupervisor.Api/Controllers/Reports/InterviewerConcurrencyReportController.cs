using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Reports
{
    [Authorize(Policy = "AccessReportsPolicy")]
    public class InterviewerConcurrencyReportController : ControllerBase
    {
        private readonly IInterviewerConcurrencyReportService _interviewerConcurrencyService;
        public InterviewerConcurrencyReportController(IInterviewerConcurrencyReportService interviewerConcurrencyService)
        {
            _interviewerConcurrencyService = interviewerConcurrencyService;
        }

        [HttpGet("/reports/interviewerconcurrencyreport")]
        public async Task<InterviewerConcurrencyReport> BuildReport(DateTime from, DateTime to, bool filterByCallCenter = false)
        {
                var report = await _interviewerConcurrencyService.BuildReport(from, to, filterByCallCenter);
                return report;
        }
    }
}