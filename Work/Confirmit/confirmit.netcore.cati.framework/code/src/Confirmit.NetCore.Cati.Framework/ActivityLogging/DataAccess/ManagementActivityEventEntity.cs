using System;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.DataAccess
{
    public class ManagementActivityEventEntity
    {
        public int EventTypeId { get; set; }
        public string EventCategory { get; set; }
        public string EventTypeName { get; set; }
        public string ServerName { get; set; }
        public int CompanyId { get; set; }
        public string UserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
        public int Duration { get; set; }
        public int ObjectId { get; set; }
        public string ObjectName { get; set; }
        public string ProjectId { get; set; }
        public int? SurveySid { get; set; }
        public string DetailsXml { get; set; }
        public string DetailsYaml { get; set; }
        public string Message { get; set; }
    }
}