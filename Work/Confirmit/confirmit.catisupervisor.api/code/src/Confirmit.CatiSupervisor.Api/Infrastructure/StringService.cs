using System;
using System.Collections.Generic;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public static class StringService
{
    public static string Join(string separator, string wrapper, IEnumerable<string> strings)
    {
        return string.Join(separator, strings.Select(x => String.Format(wrapper, x)).ToArray());
    }

    public static string Join<T>(string separator, Func<T, string> wrapper, IEnumerable<T> data)
    {
        return string.Join(separator, data.Select(wrapper).ToArray());
    }

    public static string Join<T>(IEnumerable<T> arr)
    {
        return Join(",", arr);
    }

    public static string Join<T>(string separator, IEnumerable<T> arr)
    {
        if (arr == null)
            return null;
        
        var enumerable = arr.ToList();
        if (!enumerable.Any())
            return null;
        
        return string.Join(separator, enumerable);
    }
}