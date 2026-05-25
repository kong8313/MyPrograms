using System;
using System.Collections.Generic;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    /// <summary>
    /// Represents collection of SearchParameter items.
    /// </summary>
    public class SearchParameterCollection : List<SearchParameter>
    {
        public SearchParameterCollection()
        {
        }

        public SearchParameterCollection(IEnumerable<SearchParameter> collection)
            : base(collection)
        {
        }
    }
}