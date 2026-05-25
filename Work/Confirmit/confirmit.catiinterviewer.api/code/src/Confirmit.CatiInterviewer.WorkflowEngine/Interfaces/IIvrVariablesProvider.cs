using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IIvrVariablesProvider
    {
        IList<VoiceXmlVariableModel> ConvertToIvrVariables(KeyValuePair<string, string>[] variables);

        int? GetPersonSid(KeyValuePair<string, string>[] variables);

        int? GetInterviewId(KeyValuePair<string, string>[] variables);
    }
}
