using System;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Appointment
    {
        public DateTime Time;
        public DateTime? ExpTime;
        public int State;
        public string ContactName;
        public int TimeZoneId;
    }
}
