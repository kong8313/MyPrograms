using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryAppointmentQueries : IAppointmentQueries
    {
        private readonly TestContext _context;

        private readonly List<(int CompanyId, Appointment Appointment)> _appointments =
            new List<(int companyId, Appointment appointment)>();

        public MemoryAppointmentQueries(TestContext context)
        {
            _context = context;

            foreach (var interview in context.Interviews)
            {
                if (interview.Value?.Data?.Appointment != null)
                    _appointments.Add((
                        context.Company.Id,
                        ConvertToAppointment(interview.Value, interview.Value.Data.Appointment)
                        ));
            }
        }

        public Task<int> InsertAsync(int companyId, Appointment appointment)
        {
            appointment.Id = _context.GetNextId();
            var interview = _context.Interviews.Single(x => x.Value.Id == appointment.InterviewId).Value;
            appointment.SurveyId = interview.Survey.SurveyId;

            _appointments.Add((companyId, appointment));
            return Task.FromResult(appointment.Id);
        }

        public Task TryDeleteActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId)
        {
            var count = _appointments.RemoveAll(x =>
                    x.CompanyId == companyId &&
                    x.Appointment.SurveyId == surveyId &&
                    x.Appointment.InterviewId == interviewId);
            return Task.FromResult(count);
        }

        public Task<IEnumerable<Appointment>> GetActiveBySurveyAndInterviewAsync(int companyId, int surveyId, int interviewId)
        {
            return Task.FromResult(
                _appointments
                    .Where(x => x.CompanyId == companyId &&
                                x.Appointment.SurveyId == surveyId &&
                                x.Appointment.InterviewId == interviewId)
                    .Select(x => x.Appointment));
        }

        public Task<IEnumerable<Appointment>> GetByProjectAsync(int companyId, string projectId)
        {
            var survey = _context.Surveys.Values.Single(x => x.ProjectId == projectId);

            var result = _appointments
                .Where(x => x.CompanyId == companyId &&
                            x.Appointment.SurveyId == survey.SurveyId)
                .Select(x => x.Appointment);
            return Task.FromResult(result);
        }

        public Task<IEnumerable<Appointment>> GetByProjectAndInterviewAsync(int companyId, string projectId, int interviewId)
        {
            var survey = _context.Surveys.Values.Single(x => x.ProjectId == projectId);

            var result = _appointments
                .Where(x => x.CompanyId == companyId &&
                            x.Appointment.SurveyId == survey.SurveyId &&
                            x.Appointment.InterviewId == interviewId)
                .Select(x => x.Appointment);
            return Task.FromResult(result);
        }

        private Appointment ConvertToAppointment(InterviewRef interview, Confirmit.NetCore.Cati.TestFramework.Data.Appointment appointment)
        {
            if (appointment == null)
                return null;

            return new Appointment
            {
                Id = _context.GetNextId(),
                SurveyId = interview.Survey.SurveyId,
                InterviewId = interview.Id,
                Time = appointment.Time,
                ExpTime = appointment.ExpTime,
                State = appointment.State,
                ContactName = appointment.ContactName,
                TimeZoneId = appointment.TimeZoneId
            };
        }

        public Task<IEnumerable<BvSpGetAllAppointmentsForUserEntity>> GetAllAsync(int companyId, int personId)
        {
            throw new System.NotImplementedException();
        }
    }
}