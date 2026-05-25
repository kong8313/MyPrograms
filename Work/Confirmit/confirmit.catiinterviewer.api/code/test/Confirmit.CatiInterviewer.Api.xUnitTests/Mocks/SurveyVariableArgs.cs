using System;
using System.Collections.Generic;
using System.Text;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class SurveyVariableArgs
    {
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string VariableName { get; set; }
        public string Value { get; set; }
    }
}
