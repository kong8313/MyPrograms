using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{
    public class SurveysListItem : SurveyBaseListItem
    {
        public int ScheduleId { get; set; }
        public string ScheduleName { get; set; }

        /// <summary>
        /// See <see cref="Confirmit.NetCore.Cati.Framework.Common.SurveyState"/> for possible values.
        /// </summary>
        public int State { get; set; }
        public int TotalSampleSize { get; set; }
        public int FreshSampleInterviewsCount { get; set; }
        public int ScheduledInterviewsCount { get; set; }
        public int CompletedInterviewsCount { get; set; }
        public int ActiveInterviewsCount { get; set; }

        /// <summary>
        /// See <see cref="AuthoringService.DialMode"/> for possible values.
        /// </summary>
        public int DialMode { get; set; }
        public int ExtendedStatusListId { get; set; }
        public string ExtendedStatusListName { get; set; }
        public int? Target { get; set; }
        public string Comment { get; set; }
        public bool? IsStateLocked { get; set; }        
    }
}
