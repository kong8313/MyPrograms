using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Call
    {
        public CallState State = CallState.Scheduled;
        public CallTypes Type = CallTypes.Outbound;
        public bool IsDefined;
        public int Priority = 1;
        public DateTime TimeInShift = DateTime.Parse("1899-12-30 00:00:00.000");

        public Call(bool isDefined = true)
        {
            IsDefined = isDefined;
        }
    }
}
