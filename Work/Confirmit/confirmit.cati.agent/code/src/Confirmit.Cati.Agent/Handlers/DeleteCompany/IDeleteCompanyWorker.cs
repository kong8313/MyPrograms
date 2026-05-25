using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Handlers.DeleteCompany
{
    internal interface IDeleteCompanyWorker
    {
        Task Execute(DeleteCompanyMessage message);
    }
}