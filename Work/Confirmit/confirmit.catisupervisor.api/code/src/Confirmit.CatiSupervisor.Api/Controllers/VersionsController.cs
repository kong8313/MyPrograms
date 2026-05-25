using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessCatiSupervisorPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class VersionsController : ControllerBase
    {
        private readonly IVersionsProvider _versionProvider;
        public VersionsController(IVersionsProvider versionProvider)
        {
            _versionProvider = versionProvider;
        }

        [HttpGet]
        public IEnumerable<VersionInfo> Get()
        {
            return _versionProvider.GetAll().ToArray();
        }
    }
}
