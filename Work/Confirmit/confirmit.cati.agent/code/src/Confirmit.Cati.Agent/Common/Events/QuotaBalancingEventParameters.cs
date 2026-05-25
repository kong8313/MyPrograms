using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Common.Events;

[Serializable]
public class QuotaBalancingEventParameters : ManagementActivityEventDetails
{
    public class PromotedCell
    {
        public int QuotaId;

        public int CellId;

        public string CellInfo;

        public int Count;
    }

    public List<PromotedCell> PromotedCells = new();
}