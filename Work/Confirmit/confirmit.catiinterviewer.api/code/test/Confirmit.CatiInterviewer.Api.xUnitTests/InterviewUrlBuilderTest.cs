using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools
{
    public class InterviewUrlBuilderTest
    {
        private const string Url =
            @"http://localhost/wix/cati_p1000292.aspx?__sid__=c0x6zNdCNjoohTGrF6c51mXdPvnnT_RIfY_S0FDsPcFtvyBeP8OhoL309q4xTu-Zz9IzJK-c1kzBslFMqFB2kUcR_a76ZY-jY1e_uXBkaPiFNHbU1Gxodfd7Iprd9su-0&l=9&__catiinterviewerid=35&__resume=1";
        [Fact]
        public void ReplaceResumeParameter_Success()
        {
            var convertedUrl = InterviewUrlBuilder.BuildContinueInterviewUrl(Url, 9);
            Assert.Contains(InterviewUrlBuilder.ReloadParameter, convertedUrl);
            Assert.DoesNotContain(InterviewUrlBuilder.ResumeParameter, convertedUrl);
        }

        [Fact]
        public void ReplaceLanguageParameter_Success()
        {
            var convertedUrl = InterviewUrlBuilder.SetLanguageInUrl(Url, 19);
            Assert.Contains("l=19", convertedUrl);
            Assert.DoesNotContain("l=9", convertedUrl);
        }

        [Fact]
        public void ReplaceResumeOrReloadWithReviewing_Success()
        {
            var convertedUrl = InterviewUrlBuilder.BuildContinueInterviewUrl(Url, 9);
            convertedUrl = InterviewUrlBuilder.BuildReviewUrl(convertedUrl, 9);

            Assert.Contains(InterviewUrlBuilder.ReviewingParameter, convertedUrl);
            Assert.DoesNotContain(InterviewUrlBuilder.ResumeParameter, convertedUrl);
            Assert.DoesNotContain(InterviewUrlBuilder.ReloadParameter, convertedUrl);

            convertedUrl = InterviewUrlBuilder.BuildContinueInterviewUrl(convertedUrl, 9);
            Assert.Contains(InterviewUrlBuilder.ReloadParameter, convertedUrl);
            Assert.Contains(InterviewUrlBuilder.ReviewingParameter, convertedUrl);
        }
    }
}
