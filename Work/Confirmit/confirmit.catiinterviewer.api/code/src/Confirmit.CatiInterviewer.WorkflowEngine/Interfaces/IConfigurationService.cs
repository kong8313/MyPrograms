using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IConfigurationService
    {
        void SetSetting(string name, string value, int companyId);
        Task<Settings> GetSettings(int companyId);
        string GetSetting(string name, int companyId);
        string GetSetting(string name, int companyId, string defaultValue);
        string GetSettingWithNoCache(string name, int companyId);
        void SetClientVersion(AppType appType, string version);
    }
}
