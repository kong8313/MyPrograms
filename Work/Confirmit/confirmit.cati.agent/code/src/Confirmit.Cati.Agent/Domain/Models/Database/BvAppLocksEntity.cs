using System;

namespace Confirmit.Cati.Agent.Domain.Models.Database
{
    public class BvAppLocksEntity
    {
        public DateTime? TimeLockEnter { get; set; }
        public DateTime? TimeLockLeave { get; set; }
        public bool? IsLockHeld { get; set; }
        public string ResourceOwner { get; set; }
        public string ResourceName { get; set; }
        public string ServerName { get; set; }
    }
}