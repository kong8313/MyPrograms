using System;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.NetCore.Cati.TestFramework;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    public static class ConsoleDataExtensions
    {
        public static void AssertStartedInterview(this TypedConsoleData<InterviewingOperationData> state, InterviewRef interview)
        {
            Assert.False(string.IsNullOrWhiteSpace(state.Operation.SurveyName));
            Assert.True(Uri.IsWellFormedUriString(state.Operation.InterviewUrl, UriKind.Absolute));
            Assert.NotEmpty(state.Operation.SurveyLanguages);

            if (interview != null)
            {
                Assert.Equal(interview.Survey.ProjectId, state.Operation.ProjectId);
                Assert.Equal(interview.Id, state.Operation.InterviewId);
            }
        }
    }
}
