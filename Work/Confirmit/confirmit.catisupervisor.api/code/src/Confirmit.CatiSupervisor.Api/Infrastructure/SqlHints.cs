using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public static class SqlHints
    {
        private static string UseHint = "-- use hint:";
        public static string Recompile = UseHint + " option recompile" + Environment.NewLine;
        public static string ForceOrder = UseHint + " option force order" + Environment.NewLine;
    }
}
