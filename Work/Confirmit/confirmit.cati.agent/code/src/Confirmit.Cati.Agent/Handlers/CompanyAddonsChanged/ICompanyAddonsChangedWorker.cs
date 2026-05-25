using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged
{
    internal interface ICompanyAddonsChangedWorker
    {
        Task Execute(CompanyAddonsChangedMessage message);
    }
}