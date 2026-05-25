using System;
using System.Collections.Generic;
using System.Text;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class StationInfo
    {
        public int DialerId { get; set; }
        public bool IsLocal { get; set; }
        public string ExtensionNumber { get; set; }
        public string StationId { get; set; }

        public override string ToString()
        {
            return $"[DialerId: {DialerId}, ExtensionNumber: {ExtensionNumber}, IsLocal: {IsLocal}, StationId: '{StationId }']";
        }
    }
}
