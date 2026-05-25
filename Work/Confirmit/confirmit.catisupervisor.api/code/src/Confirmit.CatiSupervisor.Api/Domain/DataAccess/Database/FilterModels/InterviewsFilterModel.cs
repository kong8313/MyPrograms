using Confirmit.NetCore.Cati.Framework.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.FilterModels
{
    public class InterviewsFilterModel
    {
        public int SurveyId { get; set; }
        public int[] ExtendedStatusIds { get; set; }
        public CallState[] CallStates { get; set; }
        public string AssignedResourceName { get; set; }
        public string LastInterviewerName { get; set; }
        public bool? Scheduled { get; set; }
    }
}
