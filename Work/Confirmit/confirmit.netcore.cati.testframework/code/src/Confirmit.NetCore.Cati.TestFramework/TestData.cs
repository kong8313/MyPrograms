using System.Collections.Generic;
using Confirmit.NetCore.Cati.TestFramework.Data;

namespace Confirmit.NetCore.Cati.TestFramework
{
    public class TestData
    {
        public Survey[] Surveys { get; set; } = { };
        public Person[] Persons { get; set; } = { };
        public PersonGroup[] PersonGroups { get; set; } = { };
        public Dialer[] Dialers { get; set; } = { };
        public Dictionary<string, object> SystemSettings { get; set; } = new Dictionary<string, object>();
        public SchedulingScript[] SchedulingScripts = { };
        public Company Company { get; set; } = new Company();
        public BreakType[] BreakTypes { get; set; } = { };
        public CallCenter[] CallCenters { get; set; } = { CallCenter.Default };
        public ExternalNumber[] ExternalNumbers { get; set; } = new ExternalNumber[] { };
        public Message[] Messages { get; set; } = new Message[] { };
        public BlacklistItem[] BlacklistItems { get; set; } = { };
    }
}
