using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class LookupInterviewInfo
    {
        public SurveyInfo Survey { get; set; }
        public InterviewInfo Interview { get; set; }
        public CallInfo Call { get; set; }
        public ActiveDial ActiveDial { get; set; }
        public CallOutcome CallOutcome { get; set; }

        public LookupInterviewInfo()
        {

        }

        public LookupInterviewInfo(SurveyInfo survey, InterviewInfo interview, CallInfo call, ActiveDial activeDial, CallOutcome callOutcome)
        {
            Survey = survey;
            Interview = interview;
            Call = call;
            ActiveDial = activeDial;
            CallOutcome = callOutcome;
        }
    };
}