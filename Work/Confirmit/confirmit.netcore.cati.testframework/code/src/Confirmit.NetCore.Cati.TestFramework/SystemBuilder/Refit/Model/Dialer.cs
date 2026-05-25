using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model
{
    public enum DialerDialType
    {
        Landline,
        Cellphone,
        Assisted
    }
    public class Dialer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string> DialerConnectionParameters { get; set; }
        public Dictionary<string, string> DialerConfigurationParameters { get; set; }
        public string[] WhiteList { get; set; }
        public DialerDialType DialType { get; set; }
        public bool? IsActive { get; set; }
        public DialerConfigurationType? DialerConfigurationType { get; set; }
    }
}
