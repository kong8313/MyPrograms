using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    class MemoryConfirmitConfigurationService: IConfirmitConfigurationService
    {
        public string GetConfirmitUrl()
        {
            return "http://testServer.com/confirm";
        }

        public string GetWebCatiConsoleDomain()
        {
            return "test";
        }

        public string GetMultimodeBaseURL()
        {
            return "http://test.hostname/Supervisor.Rel";
        }

        public string DeployUrl()
        {
            return "http://ahost.com";
        }

        public bool EnforceSslOnSite()
        {
            return false;
        }
    }
}
