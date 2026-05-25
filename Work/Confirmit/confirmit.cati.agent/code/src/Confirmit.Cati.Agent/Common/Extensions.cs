using System.Collections.Generic;
using System.Linq;

namespace Confirmit.Cati.Agent.Common;

public static class Extensions
{
    public static string JoinInString(this IEnumerable<string> list, string separator)
    {
        return string.Join(separator, list.ToArray());
    }

    public static string StringJoin(this IEnumerable<string> array, string separator = ",", string format = "{0}")
    {
        return string.Join(separator, array.Select(x => string.Format(format, x)));
    }
}
