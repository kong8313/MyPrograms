
using System;
using System.Collections.Generic;
using System.Text;

namespace Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings
{
    public class SystemSetting
    {
        public string SystemName { get; set; }
        public string DisplayName { get; set; }
        public string Group { get; set; }
        public string Description { get; set; }
        public int Type { get; set; }
        public bool Hidden { get; set; }
        public string Value { get; set; }
    }
}
