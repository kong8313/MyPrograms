using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface ICatiServerNameProvider
    {
        string Get();
    }
}
