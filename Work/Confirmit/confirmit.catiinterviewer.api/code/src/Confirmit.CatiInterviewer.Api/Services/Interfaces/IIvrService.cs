using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces;

public interface IIvrService
{
    Task ExecutePeriodicalWork(int companyId);
}