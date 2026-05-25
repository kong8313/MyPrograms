using System.Collections.Concurrent;
using Confirmit.NetCore.Cati.TestFramework.Data;

namespace Confirmit.NetCore.Cati.TestFramework
{
    public static class TestDataExtensions
    {
        public static TestContext Create(this TestData data)
        {
            var context = new TestContext();

            context.Company = new CompanyRef(777, data.Company);

            foreach (var callCenter in data.CallCenters)
            {
                context.CallCenter[callCenter.Tag] = new CallCenterRef(context.GetNextId(), callCenter);
            }

            foreach (var survey in data.Surveys)
            {
                var surveyId = context.GetNextId();
                if (survey.ProjectId == null)
                {
                    survey.ProjectId = $"p{surveyId}";
                }

                var surveyRef = new SurveyRef(survey.ProjectId, surveyId, survey);
                context.Surveys[survey.Tag] = surveyRef;

                foreach (var interview in survey.Interviews)
                {
                    context.Interviews[interview.Tag] = new InterviewRef(surveyRef, context.GetNextId(), interview);
                }
            }

            foreach (var person in data.Persons ?? new Person[] { })
            {
                context.Persons[person.Tag] = new PersonRef(context.GetNextId(), person);
            }

            foreach (var group in data.PersonGroups ?? new PersonGroup[] { })
            {
                context.PersonGroups[group.Tag] = new PersonGroupRef(context.GetNextId(), group);
            }

            foreach (var dialer in data.Dialers ?? new Dialer[] { })
            {
                context.Dialers[dialer.Tag] = new DialerRef(dialer.Id, dialer);
            }

            foreach (var externalNumber in data.ExternalNumbers ?? new ExternalNumber[] { })
            {
                context.ExternalNumbers[externalNumber.Tag] = new ExternalNumberRef(context.GetNextId(), externalNumber);
            }

            context.SystemSettings = new ConcurrentDictionary<string, object>(data.SystemSettings);

            foreach (var breakType in data.BreakTypes)
            {
                if (breakType.Name == null)
                {
                    breakType.Name = $"Test break type Tag = {breakType.Tag}";
                }

                context.BreakTypes[breakType.Tag] = new BreakTypeRef(context.GetNextId(), breakType);
            }

            foreach (var message in data.Messages ?? new Message[] { })
            {
                context.Messages[message.Tag] = new MessageRef(context.GetNextId(), message);
            }

            foreach (var blacklistItem in data.BlacklistItems ?? new BlacklistItem[] { })
            {
                context.BlackListItems[blacklistItem.Tag] = new BlacklistItemRef(blacklistItem);
            }

            return context;
        }

        public static int GetNextId(this TestContext testContext)
        {
            return testContext.MaxId++;
        }
    }
}
