using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using Dapper;
using Confirmit.Cati.Agent.Domain.Models.Database;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;
using Confirmit.Cati.Agent.xIntegrationTests.Tools;

namespace Confirmit.Cati.Agent.xIntegrationTests.Reviewer
{
    public class ReviewerServiceTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        ReviewerService _reviewerService;
        ISqlConnectionProvider _sqlConnectionProvider;

        public ReviewerServiceTest(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
            _sqlConnectionProvider = new SqlConnectionProvider();
            var reviewerQueries = new ReviewerQueries(_sqlConnectionProvider);
            var surveyQueries = new SurveyQueries(_sqlConnectionProvider);
            var logger = new Logger<ReviewerService>(new TestLoggerFactory(outputHelper));
            _reviewerService = new ReviewerService(reviewerQueries, surveyQueries, logger);
        }

        [Fact]
        public async Task UpdateSessionStatus_SessionStatusUpdated()
        {
            var testData = new TestData
            {
                Surveys = new[] {
                    new Survey() {
                        Tag = "S1",
                        Interviews = new[] {
                            new Interview { Tag = "S1.I1" },
                            new Interview { Tag = "S1.I2" },
                            new Interview { Tag = "S1.I3" },
                            new Interview { Tag = "S1.I4" },
                            new Interview { Tag = "S1.I5" },
                            new Interview { Tag = "S1.I6" }

                        }
                    }
                }
            };

            var context = await testData.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var interview1 = context.Interviews["S1.I1"].Id;
            var interview2 = context.Interviews["S1.I2"].Id;
            var interview3 = context.Interviews["S1.I3"].Id;
            var interview4 = context.Interviews["S1.I4"].Id;
            var interview5 = context.Interviews["S1.I5"].Id;
            var interview6 = context.Interviews["S1.I6"].Id;

            await _reviewerService.UpdateSessionStatus(context.Company.Id, survey.Data.ProjectId,
                new List<int>() { interview1, interview2 }, SessionStatus.New);
            await _reviewerService.UpdateSessionStatus(context.Company.Id, survey.Data.ProjectId,
                new List<int>() { interview3 }, SessionStatus.Started);
            await _reviewerService.UpdateSessionStatus(context.Company.Id, survey.Data.ProjectId,
               new List<int>() { interview4 }, SessionStatus.Completed);

            var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(context.Company.Id);
            var sql = "Select * from BvInterview where SurveySID = @SurveyId";
            var interviews = await conn.QueryAsync<BvInterviewEntity>(sql, new { SurveyId = survey.SurveyId });

            Assert.Equal((byte)ReviewStatus.SentToReview, interviews.Single(x => x.ID == interview1).ReviewStatus);
            Assert.Equal((byte)ReviewStatus.SentToReview, interviews.Single(x => x.ID == interview2).ReviewStatus);
            Assert.Equal((byte)ReviewStatus.ReviewStarted, interviews.Single(x => x.ID == interview3).ReviewStatus);
            Assert.Equal((byte)ReviewStatus.ReviewCompleted, interviews.Single(x => x.ID == interview4).ReviewStatus);
            Assert.Equal((byte)ReviewStatus.NotSentToReview, interviews.Single(x => x.ID == interview5).ReviewStatus);
            Assert.Equal((byte)ReviewStatus.NotSentToReview, interviews.Single(x => x.ID == interview6).ReviewStatus);
        }
    }
}
