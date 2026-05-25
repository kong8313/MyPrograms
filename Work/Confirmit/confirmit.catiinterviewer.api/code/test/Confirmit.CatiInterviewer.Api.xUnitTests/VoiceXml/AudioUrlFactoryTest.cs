using System.Collections.Generic;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.VoiceXml
{
    public class AudioUrlFactoryTest
    {
        [Fact]
        public void CreateAudioUrlForNotExistedLangId_AudioUrlIsCreatedForFileWithoutLangId()
        {
            const int companyId = 77;
            const string projectId = "p1000191";
            const string customerCrypticFolder = "PYAMLMFAKKOYIBEYNHKRJRBIMIEALXOH";
            const string questionId = "q1";
            const string audioFileExtension = ".wav";
            const string notExistedLanguageId = "123";
            
            var mockCustomerCrypticFolder = new Mock<ICustomerCrypticFolder>();
            mockCustomerCrypticFolder.Setup(s => s.GetName(It.IsAny<int>())).Returns(customerCrypticFolder);
            var mockRemoteFile = new Mock<IRemoteFile>();
            mockRemoteFile.Setup(s => s.Exists(It.IsAny<string>())).Returns(false);
            
            var inMemorySettings = new Dictionary<string, string>
            {
                { AudioUrlFactory.DefaultAudioFileExtensionSectionName, audioFileExtension }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
            
            var target = new AudioUrlFactory(
                mockCustomerCrypticFolder.Object, mockRemoteFile.Object, new MemoryConfirmitConfigurationService(), configuration);

            const string expected = "http://ahost.com/isa/PYAMLMFAKKOYIBEYNHKRJRBIMIEALXOH/p1000191/q1" + audioFileExtension;

            var actual = target.Create(companyId, projectId, questionId, notExistedLanguageId);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CreateAudioUrlForExistedLangId_AudioUrlIsCreated()
        {
            const int companyId = 77;
            const string projectId = "p1000191";
            const string customerCrypticFolder = "PYAMLMFAKKOYIBEYNHKRJRBIMIEALXOH";
            const string questionId = "q1";
            const string audioFileExtension = ".wav";
            const string existedLanguageId = "9";

            
            var mockCustomerCrypticFolder = new Mock<ICustomerCrypticFolder>();
            mockCustomerCrypticFolder.Setup(s => s.GetName(It.IsAny<int>())).Returns(customerCrypticFolder);
            var mockRemoteFile = new Mock<IRemoteFile>();
            mockRemoteFile.Setup(s => s.Exists(It.IsAny<string>())).Returns(true);
            
            var inMemorySettings = new Dictionary<string, string>
            {
                { AudioUrlFactory.DefaultAudioFileExtensionSectionName, audioFileExtension }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
            
            var target = new AudioUrlFactory(
                mockCustomerCrypticFolder.Object, mockRemoteFile.Object, new MemoryConfirmitConfigurationService(), configuration);

            const string expected = "http://ahost.com/isa/PYAMLMFAKKOYIBEYNHKRJRBIMIEALXOH/p1000191/q1_" + existedLanguageId + audioFileExtension;

            var actual = target.Create(companyId, projectId, questionId, existedLanguageId);

            Assert.Equal(expected, actual);
        }
    }
}