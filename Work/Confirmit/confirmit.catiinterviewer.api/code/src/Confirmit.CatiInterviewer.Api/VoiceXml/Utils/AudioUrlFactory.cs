using System.Configuration;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.Common;
using Confirmit.Configuration;
using Microsoft.Extensions.Configuration;

namespace Confirmit.CatiInterviewer.Api.VoiceXml.Utils
{
    public class AudioUrlFactory : IAudioUrlFactory
    {
        public const string rootFolder = "/isa"; // This is hardcoded in the authoring code
        public const string DefaultAudioFileExtensionSectionName = "DefaultAudioFileExtension";
        private IConfirmitConfigurationService _confirmitConfigurationService { get; }
        private IConfiguration _configuration { get; }

        private readonly ICustomerCrypticFolder _customerCrypticFolder;
        private readonly IRemoteFile _remoteFile;

        public AudioUrlFactory (
            ICustomerCrypticFolder customerCrypticFolder,
            IRemoteFile remoteFile, 
            IConfirmitConfigurationService confirmitConfigurationService,
            IConfiguration configuration)
        {
            _customerCrypticFolder = customerCrypticFolder;
            _remoteFile = remoteFile;
            _confirmitConfigurationService = confirmitConfigurationService;
            _configuration = configuration;
        }

        public string Create(int companyId, string projectId, string questionId, string langId)
        {
            var deployUrl = _confirmitConfigurationService.DeployUrl();
            var crypticCompanyFolder = _customerCrypticFolder.GetName(companyId);
            var projectUrl = deployUrl + rootFolder + "/" + crypticCompanyFolder + "/" + projectId + "/";

            var fileNameWithLang = CreateFileName(questionId, langId);
            if (_remoteFile.Exists(projectUrl + fileNameWithLang))
            {
                return projectUrl + fileNameWithLang;
            }

            return projectUrl + CreateFileName(questionId);
        }

        private string CreateFileName(string questionId, string langId = null)
        {
            if(string.IsNullOrEmpty(langId))
            {
                return questionId + _configuration.GetValue<string>(DefaultAudioFileExtensionSectionName);
            }

            return questionId + "_" + langId + _configuration.GetValue<string>(DefaultAudioFileExtensionSectionName);
        }
    }
}