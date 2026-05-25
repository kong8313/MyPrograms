using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using SupervisorService;
using CallOutcome = SupervisorService.CallOutcome;
using DialType = Confirmit.NetCore.Cati.Framework.Common.DialType;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonQueries _personQueries;
        private readonly ILoginGroupQueries _loginGroupQueries;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly IMessagesQueries _messagesQueries;
        private readonly WebServiceRetryCaller _retryCaller;

        public PersonService(IPersonQueries personQueries,
            IMultimodeServiceFactory multimodeServiceFactory,
            ILoginGroupQueries loginGroupQueries,
            IMessagesQueries messagesQueries,
            WebServiceRetryCaller retryCaller)
        {
            _personQueries = personQueries;
            _multimodeServiceFactory = multimodeServiceFactory;
            _loginGroupQueries = loginGroupQueries;
            _messagesQueries = messagesQueries;
            _retryCaller = retryCaller;
        }

        public async Task<PersonInfo> GetAsync(int companyId, int personId)
        {
            return await _personQueries.TryGetByIdAsync(companyId, personId);
        }

        public async Task ConfigureCallDelivery(int companyId, int personId)
        {
            await _personQueries.LoginSpinUpAsync(companyId, personId);

            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);

            await _retryCaller.CallAsync(
                async () => await supervisorService.ScheduleAsync(),
                nameof(supervisorService.ScheduleAsync));
        }

        public async Task ClearLoginGroupAsync(int companyId, int personId)
        {
            await _loginGroupQueries.TryDeleteByPersonIdAsync(companyId, personId);
        }

        public async Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode taskChoice)
        {
            await _personQueries.SetSelectedTaskChoiceMode(companyId, personId, taskChoice);
        }

        public async Task ClearImproperLogoutFlag(int companyId, int personId)
        {
            await _personQueries.ClearImproperLogoutFlag(companyId, personId);
        }

        public async Task<int[]> GetGroups(int companyId, int personId)
        {
            return await _personQueries.GetGroups(companyId, personId);
        }

        public async Task<PersonGroupInfo> TryGetGroupByName(int companyId, string name)
        {
            return await _personQueries.TryGetGroupByName(companyId, name);
        }

        public async Task TerminateSession(int companyId, int personId)
        {
            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);
            await _retryCaller.CallAsync(
                async () => await supervisorService.TerminateTaskByPersonAsync(personId, CallOutcome.InterruptedByInterviewer),
                nameof(supervisorService.TerminateTaskByPersonAsync));
        }

        public async Task<int> GetPersonsUnreadMessagesCount(int companyId, int personId, bool isTwoWayMessagingEnabled)
        {
            var result = await _messagesQueries.GetOneWayMessagesUnreadCount(companyId, personId);
            if (isTwoWayMessagingEnabled)
            {
                result += await _messagesQueries.GetTwoWayMessagesUnreadCount(companyId, personId);
            }
            return result;
        }

        public async Task SetPasswordUpdated(int companyId, int personId)
        {
            await _personQueries.SetPasswordUpdated(companyId, personId);
        }
        
        public async Task SetDialType(int companyId, int personId, DialType dialType)
        {
            await _personQueries.SetDialType(companyId, personId, dialType);
        }

        public async Task SaveOriginalManualTaskChoice(int companyId, int personId)
        {
            await _personQueries.SaveOriginalManualTaskChoice(companyId, personId);
        }

        public async Task SynchronizeTaskChoices(int companyId, int personId)
        {
            await _personQueries.SynchronizeTaskChoices(companyId, personId);
        }
    }
}
