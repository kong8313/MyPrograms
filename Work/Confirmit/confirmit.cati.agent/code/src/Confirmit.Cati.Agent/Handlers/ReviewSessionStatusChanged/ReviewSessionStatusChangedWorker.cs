using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged
{
    internal class ReviewSessionStatusChangedWorker : IReviewSessionStatusChangedWorker
    {
        private readonly ILogger _logger;
        private readonly ReviewerService _reviewerService;

        public ReviewSessionStatusChangedWorker(
            ILogger<ReviewSessionStatusChangedWorker> logger,
            ReviewerService reviewerService)
        {
            _logger = logger;
            _reviewerService = reviewerService;
        }

        public async Task Execute(ReviewSessionStatusChangedMessage message)
        {
            using (var metrics = CatiAgentMetrics.MessageHandlingStarted("ReviewSessionStatusChanged"))
            using (_logger.BeginReviewSessionStatusChangedScope(message))
            {
                try
                {
                    await _reviewerService.UpdateSessionStatus(message.CompanyId, message.ProjectId, message.InterviewIds, message.Status);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during updating review session status");
                    metrics.Fail();
                }
            }
        }
    }
}