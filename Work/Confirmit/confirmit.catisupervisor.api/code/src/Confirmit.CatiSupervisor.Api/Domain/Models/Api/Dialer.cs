using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class Dialer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string> DialerConnectionParameters { get; set; }
        public Dictionary<string, string> DialerConfigurationParameters { get; set; }
        public string[] WhiteList { get; set; }
        public DialType DialType { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsConnected { get; set; }
        public DialerConfigurationType? DialerConfigurationType { get; set; }
        public string DialerInterfaceVersion { get; set; }
        public string DialerDriver  { get; set; }
        public string DialerDriverVersion  { get; set; }
    }
}
