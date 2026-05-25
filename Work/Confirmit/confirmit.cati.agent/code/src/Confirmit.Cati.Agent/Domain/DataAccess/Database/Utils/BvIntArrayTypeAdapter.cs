using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database.Utils
{
    public static class BvIntArrayTypeAdapter
    {
        public static ICustomQueryParameter CreateSqlParameter(IEnumerable<int> valies)
        {
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            foreach (var value in valies)
                Add(table, value);

            return table.AsTableValuedParameter("BvIntArrayType");
        }

        private static void Add(DataTable table, int value)
        {
            var row = table.NewRow();

            row.ItemArray = new object[]
            {
                value,
            };

            table.Rows.Add(row);
        }

    }
}
