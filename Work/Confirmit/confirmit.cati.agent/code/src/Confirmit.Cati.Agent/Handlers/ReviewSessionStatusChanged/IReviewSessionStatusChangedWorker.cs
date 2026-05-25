using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged
{
    internal interface IReviewSessionStatusChangedWorker
    {
        Task Execute(ReviewSessionStatusChangedMessage message);
    }
}