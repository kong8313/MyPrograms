using System.Collections.Generic;
using System.Linq;

namespace Confirmit.NetCore.Cati.TestFramework.Common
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
