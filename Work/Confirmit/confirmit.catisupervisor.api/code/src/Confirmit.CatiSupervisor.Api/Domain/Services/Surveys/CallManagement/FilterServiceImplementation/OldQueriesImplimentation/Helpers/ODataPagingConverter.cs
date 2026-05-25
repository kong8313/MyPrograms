using Microsoft.AspNetCore.OData.Query;
using Microsoft.OData.UriParser;
using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    /// <summary>
    /// Converts OData query options to RangingArgs objects for paging and sorting
    /// </summary>
    public class ODataPagingConverter: ODataConverterBase
    {
        private const int DefaultPageSize = 50;
        private const int MaxPageSize = 1000;
        private const string DefaultSortField = "InterviewID";
        private const bool DefaultSortOrder = true; // ascending by default

        public static RangingArgs ConvertODataToRangingArgs(
            ODataQueryOptions options,
            int pageSize = DefaultPageSize
        )
        {
            if (options == null)
            {
                return new RangingArgs(
                    1,
                    pageSize,
                    new SortingArgs(DefaultSortField, DefaultSortOrder)
                );
            }

            int? skip = options.Skip?.Value;
            int? top = options.Top?.Value;

            OrderByClause orderByClause = !string.IsNullOrWhiteSpace(options.OrderBy?.RawValue) ? options.OrderBy?.OrderByClause : null;

            int skipValue = skip.HasValue && skip.Value > 0 ? skip.Value : 1;
            int topValue =
                top.HasValue && top.Value > 0 ? Math.Min(top.Value, MaxPageSize) : pageSize;

            SortingArgs sortingArgs = ParseOrderByClause(orderByClause);

            return new RangingArgs(skipValue, topValue, sortingArgs);
        }


        private static SortingArgs ParseOrderByClause(OrderByClause orderByClause)
        {
            if (orderByClause == null)
            {
                return new SortingArgs(DefaultSortField, DefaultSortOrder);
            }

            var currentTerm = orderByClause;

            string propertyName = null;
            if (currentTerm.Expression is SingleValuePropertyAccessNode propertyAccess)
            {
                propertyName = propertyAccess.Property.Name;
            }
            else if (currentTerm.Expression is SingleValueOpenPropertyAccessNode propertyOpenAccess)
            {
                propertyName = propertyOpenAccess.Name;
            }
            else
            {
                return new SortingArgs(DefaultSortField, DefaultSortOrder);
            }

            bool isAscending = currentTerm.Direction == OrderByDirection.Ascending;

            string mappedFieldName = MapJsonPropertyToColumnName(propertyName);

            if (!string.IsNullOrEmpty(mappedFieldName))
            {
                return new SortingArgs(mappedFieldName, isAscending);
            }

            return new SortingArgs(DefaultSortField, DefaultSortOrder);
        }
    }
}
