using Confirmit.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class CatiServerNameProvider : ICatiServerNameProvider
    {
        public string Get()
        {
            var multimodeBaseUrl = ConfirmitConfiguration.GetStringValue("MultimodeBaseURL", string.Empty);
            return new Uri(multimodeBaseUrl).GetComponents(UriComponents.Host, UriFormat.Unescaped);
        }
    }
}
