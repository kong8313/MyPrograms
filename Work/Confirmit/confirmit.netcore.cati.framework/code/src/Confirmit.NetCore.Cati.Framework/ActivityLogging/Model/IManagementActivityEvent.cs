using System;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.Model
{
    public interface IManagementActivityEvent : IActivityEvent
    {
        ManagementEventCategory Category { get; }
        
        /// <summary>
        /// Gets or sets the start time of the event.
        /// </summary>
        DateTime StartTime { get; set; }

        /// <summary>
        /// Gets or sets the duration of activity event.
        /// </summary>
        TimeSpan Duration { get; }

        /// <summary>
        /// Gets or sets the object ID. Object could be different for different activities.
        /// </summary>
        int ObjectId { get; set; }

        /// <summary>
        /// Gets or sets the name of the object. Object could be different for different activities.
        /// </summary>
        string ObjectName { get; set; }
        int? SurveySid { get; set; }
        string ProjectId { get; set; }

        string DetailsXml { get; }

        string DetailsYaml { get; }

        int? CompanyId { get; set; }
    }
}