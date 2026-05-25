using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.Tool;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools
{
    public static class ClientRespondentsEx
    {
        public static void AddSample(this ClientRespondents clientRespondents, TestConsole console, params Interview[] interviews)
        {
            var context = clientRespondents.Context;
            foreach (var interview in interviews)
            {
                var interviewRef = new InterviewRef(clientRespondents.Survey, context.GetNextId(), interview);
                context.Interviews[interview.Tag] = interviewRef;

                console.ServiceProvider.GetLocalService<MemoryInterviewQueries>().AddInterview(interviewRef);
            }
        }
    }
}