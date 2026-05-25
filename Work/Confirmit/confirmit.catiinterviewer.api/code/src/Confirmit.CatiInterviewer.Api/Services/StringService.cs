using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.String;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public static class StringService
    {
        public static string StringJoin(this IEnumerable<string> array, string separator = ",", string format = "{0}")
        {
            return Join(separator, array.Select(x => Format(format, x)));
        }
    }
}
