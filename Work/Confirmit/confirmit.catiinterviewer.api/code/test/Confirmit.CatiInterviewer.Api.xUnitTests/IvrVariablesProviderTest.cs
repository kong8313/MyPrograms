using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public class IvrVariablesProviderTest
    {
        [Fact]
        public void ConvertToIvrVariables_ResultIsCorrect()
        {
            var provider = new IvrVariablesProvider();
            var expectedInterviewId = 2;
            var expectedPersonSid = 3;

            var variables = MakeTestVariables(expectedInterviewId, expectedPersonSid);

            var ivrVariables = provider.ConvertToIvrVariables(variables);

            Assert.Equal(2, ivrVariables.Count);

            Assert.Equal("__catiinterviewerid", ivrVariables[0].Name);
            Assert.Equal(expectedPersonSid.ToString(), ivrVariables[0].Value);

            Assert.Equal("catiinterviewid__", ivrVariables[1].Name);
            Assert.Equal(expectedInterviewId.ToString(), ivrVariables[1].Value);
        }

        [Fact]
        public void GetObjectsFromVariables_ResultIsCorrect()
        {
            var provider = new IvrVariablesProvider();
            var expectedInterviewId = 2;
            var expectedPersonSid = 3;

            var variables = MakeTestVariables(expectedInterviewId, expectedPersonSid);

            Assert.Equal(expectedInterviewId, provider.GetInterviewId(variables));
            Assert.Equal(expectedPersonSid, provider.GetPersonSid(variables));
        }

        [Fact]
        public void NoExpectedVariables_ResultIsNull()
        {
            var provider = new IvrVariablesProvider();

            var variables = new KeyValuePair<string, string>[0];

            Assert.Null(provider.GetInterviewId(variables));
            Assert.Null(provider.GetPersonSid(variables));
        }

        private KeyValuePair<string, string>[] MakeTestVariables(
            int expectedInterviewId, int expectedPersonSid)
        {
            var variables = new KeyValuePair<string, string>[2];
            variables[0] = new KeyValuePair<string, string>("__catiinterviewerid", expectedPersonSid.ToString());
            variables[1] = new KeyValuePair<string, string>("catiinterviewid__", expectedInterviewId.ToString());

            return variables;
        }
    }
}
