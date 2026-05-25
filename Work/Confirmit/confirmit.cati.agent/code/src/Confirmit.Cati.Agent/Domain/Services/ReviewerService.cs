using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class ReviewerService
    {
        private readonly ReviewerQueries _reviewerQueries;
        private readonly SurveyQueries _surveyQueries;
        private readonly ILogger<ReviewerService> _logger;
        public ReviewerService(ReviewerQueries reviewerQueries, 
            SurveyQueries surveyQueries,
            ILogger<ReviewerService> logger)
        {
            _reviewerQueries = reviewerQueries;
            _surveyQueries = surveyQueries;
            _logger = logger;
        }

        public async Task UpdateSessionStatus(int companyId, string projectId, IEnumerable<int> interviewIds, SessionStatus status)
        {
            var reviewStatus = MapSessionStatusToReviewStatus(status);

            var surveyId = (await _surveyQueries.GetByProjectId(companyId, projectId)).SID;

            await _reviewerQueries.UpdateSessionStatus(companyId, surveyId, interviewIds, (byte)reviewStatus);
        }

        private ReviewStatus? MapSessionStatusToReviewStatus(SessionStatus sessionStatus)
        {
            if (sessionStatus == SessionStatus.New) return ReviewStatus.SentToReview;
            if (sessionStatus == SessionStatus.Started) return ReviewStatus.ReviewStarted;
            if (sessionStatus == SessionStatus.Completed) return ReviewStatus.ReviewCompleted;

            throw new Exception("Unknown interview session status - " + sessionStatus);
        }
    }

    public enum SessionStatus
    {
        New,
        Started,
        Completed
    }

    public enum ReviewStatus : byte
    {
        NotSentToReview,
        SentToReview,
        ReviewStarted,
        ReviewCompleted
    }
}
