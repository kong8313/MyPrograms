using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class RespondentStub
    {
        public RespondentStub(int interviewId)
        {
            InterviewId = interviewId;
        }

        public int InterviewId { get; set; }
        public int CallAttempt { get; set; }
        public int TotalAttempt { get; set; }
        
        public int? Its { get; set; }
        public string Status { get; set; }
    }
}