using Confirmit.CatiInterviewer.Api.VoiceXml;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class SurveyExtraDataTest
    {
        [Fact]
        public void IsAudioAvailableDefaultValueIsTrue()
        {
            var target = new SurveyExtraData();

            Assert.True(target.IsAudioAvailable, "IsAudioAvailable expected to be 'true' by default");
        }
    }
}