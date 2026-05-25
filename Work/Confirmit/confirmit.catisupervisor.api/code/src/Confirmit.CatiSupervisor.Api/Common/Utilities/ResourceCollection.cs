using Confirmit.NetCore.Rest.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class ResourceCollection<T>
    {
        public int ItemCount { get; set; }
        public int TotalCount { get; set; }

        public ResourceCollection()
        {
            Items = Enumerable.Empty<T>();
        }
        public IEnumerable<T> Items { get; set; }
    }
}
