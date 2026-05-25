using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IAppointmentQueries
    {
        Task<int> InsertAsync(int companyId, Appointment appointment);
        Task TryDeleteActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId);
        Task<IEnumerable<Appointment>> GetActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId);
        Task<IEnumerable<BvSpGetAllAppointmentsForUserEntity>> GetAllAsync(int companyId, int personId);
    }
}
