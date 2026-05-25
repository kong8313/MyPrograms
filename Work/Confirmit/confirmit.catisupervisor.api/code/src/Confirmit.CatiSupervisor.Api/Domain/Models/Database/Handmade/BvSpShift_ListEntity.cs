using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public partial class BvSpShift_ListEntity
    {
        public int? ID { get; set; }
        public int? CycleType { get; set; }
        public int? StartDayOfWeek { get; set; }
        public DateTime? StartTime { get; set; }
        public int? FinishDayOfWeek { get; set; }
        public DateTime? FinishTime { get; set; }
        public int? TimezoneID { get; set; }
        public int? ShiftTypeID { get; set; }
    }
}
