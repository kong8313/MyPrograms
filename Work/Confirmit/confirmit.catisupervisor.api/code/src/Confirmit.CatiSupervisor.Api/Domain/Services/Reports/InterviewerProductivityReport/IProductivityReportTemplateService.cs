using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports
{
    public interface IProductivityReportTemplateService
    {
        Task<IEnumerable<InterviewerProductivityReportTemplate>> GetTemplatesListForCurrentUser();

        Task<KeyValuePair<InterviewerProductivityReportTemplateServiceCommandResult,
            InterviewerProductivityReportTemplate>> GetTemplate(int id);
        Task<InterviewerProductivityReportTemplateServiceCommandResult> UpdateTemplate(InterviewerProductivityReportTemplate template);
        Task<InterviewerProductivityReportTemplateServiceCommandResult> DeleteTemplate(int id);
        Task<(InterviewerProductivityReportTemplateServiceCommandResult, InterviewerProductivityReportTemplate)> CreateTemplate(InterviewerProductivityReportTemplate template);
        Task<InterviewerProductivityReportTemplateServiceCommandResult> SetTemplateAsDefault(int id);
        Task<InterviewerProductivityReportTemplate> GetSystemTemplate();
        Task<InterviewerProductivityReportTemplate> GetTemplateWithoutCheck(int id);
    }
}
