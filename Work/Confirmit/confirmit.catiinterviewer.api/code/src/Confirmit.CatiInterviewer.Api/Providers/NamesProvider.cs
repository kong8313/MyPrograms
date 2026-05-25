using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api
{
    public class NamesProvider
    {
        private const string DefaultDatabase = "ConfirmitCATIV15";
        private const string DatabasePrefix = "ConfirmitCATIV15_";

        public static string GetDatabaseNameByCompany(int companyId)
        {
            if (companyId == 0)
            {
                return DefaultDatabase;
            }

            return DatabasePrefix + companyId;
        }
    }
}
