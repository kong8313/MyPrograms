using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IConfirmitConfigurationService
    {
        string GetConfirmitUrl();
        string GetWebCatiConsoleDomain();
        string GetMultimodeBaseURL();
        string DeployUrl();
        bool EnforceSslOnSite();
    }
}
