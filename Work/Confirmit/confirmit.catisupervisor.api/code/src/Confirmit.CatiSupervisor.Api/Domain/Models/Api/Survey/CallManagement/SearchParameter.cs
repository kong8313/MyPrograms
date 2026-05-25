using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class SearchParameter
    {
        /// <summary>
        /// Gets/sets name of column to search in.
        /// </summary>
        public string ColumnName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets/sets value to search for.
        /// </summary>
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Gets/sets type of column to search.
        /// </summary>
        public SearchColumnType ColumnType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets/sets search operator.
        /// </summary>
        public SearchOperator Operator
        {
            get;
            set;
        }
    }
}