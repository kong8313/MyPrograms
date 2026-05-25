using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.Extensions.Logging;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public static class QueryableODataCustomExtensions
{
    public static ODataQueryResult<T> ApplyQueryWithNoStableOrdering<T>(this IQueryable<T> queryable,
        HttpRequest request,
        IEdmModel model, ILogger<object> logger)
        where T : class
    {
        ODataQueryOptions<T> odataQueryOptions = new ODataQueryOptions<T>(new ODataQueryContext(model, typeof(T), new ODataPath(Array.Empty<ODataPathSegment>())), request);
        ODataQuerySettings querySettings = new ODataQuerySettings()
        {
            TimeZone = TimeZoneInfo.Utc,
            EnsureStableOrdering = false // disable stable ordering, otherwise odata adds ordering by id to all queries
        };
        int num = Queryable.Count<T>(odataQueryOptions.Filter == null ? queryable : (IQueryable<T>)odataQueryOptions.Filter.ApplyTo((IQueryable)queryable, querySettings));
        IQueryable<T> source = (IQueryable<T>)odataQueryOptions.ApplyTo((IQueryable)queryable, querySettings);
        return new ODataQueryResult<T>()
        {
            TotalCount = num,
            Items = (IEnumerable<T>)source.ToList<T>()
        };
    }
}