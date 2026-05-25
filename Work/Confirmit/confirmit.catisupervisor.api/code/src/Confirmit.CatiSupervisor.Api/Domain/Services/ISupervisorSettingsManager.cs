using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface ISupervisorSettingsManager
    {
        Task<string> GetTableDensity();
        Task<bool> SetTableDensity(string density);
        Task<bool> SetIsNewStyle(bool isNewStyle);
        Task<BvCallManagementViews> GetCallManagementViews();
        Task AddCallManagementView(BvCallManagementView view);
        Task UpdateCallManagementView(string viewName, BvCallManagementView view);
        Task DeleteCallManagementView(string viewName);
    }
}