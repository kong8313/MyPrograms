using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;


namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IPersonService
    {
        Task<PersonInfo> GetAsync(int companyId, int personId);
        Task ConfigureCallDelivery(int companyId, int personId);
        Task ClearLoginGroupAsync(int companyId, int personId);
        Task SetSelectedTaskChoiceMode(int companyId, int personId, TaskChoiceMode taskChoicePermission);
        Task ClearImproperLogoutFlag(int companyId, int personId);
        Task<int[]> GetGroups(int companyId, int personId);
        Task<PersonGroupInfo> TryGetGroupByName(int companyId, string name);
        Task TerminateSession(int companyId, int personId);
        Task<int> GetPersonsUnreadMessagesCount(int companyId, int personId, bool isTwoWayMessagingEnabled);
        Task SetPasswordUpdated(int companyId, int personId);
        Task SetDialType(int companyId, int personId, DialType dialType);
        Task SaveOriginalManualTaskChoice(int companyId, int personId);
        Task SynchronizeTaskChoices(int companyId, int personId);
    }
}