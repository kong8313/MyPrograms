using System;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation;


namespace Confirmit.CATI.Core.Services.FilterServiceImplementation
{
    class AggregateFactory
    {
        private const string aggregate = "COUNT(*) CNT";

        public static BaseQuery CreateAggregateQuery(FilterGenerateMode filterMode, int surveySID, int stateGroupID)
        {
            BaseQuery result = null;

            switch (filterMode)
            {
                case FilterGenerateMode.ScheduledInterviews:
                case FilterGenerateMode.ScheduledInterviewIds:
                    {
                        result = new ScheduledInterviewIDsQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.CallsAvailableNow:
                    {
                        result = new AvailableNowIDsQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.AllInterviews:
                case FilterGenerateMode.AllInterviewIds:
                    {
                        result = new InterviewIDsQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.AllInterviewStates:
                    {
                        result = new InterviewsStatesQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.SuspendedInterviews:
                case FilterGenerateMode.SuspendedInterviewIds:
                    {
                        result = new SuspendedInterviewIDsQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.HighPriorityInterviews:
                case FilterGenerateMode.HighPriorityInterviewIds:
                    {
                        result = new HighPriorityInterviewIDsQuery(surveySID, stateGroupID);
                        break;
                    }
                case FilterGenerateMode.SentToDialerInterviews:
                case FilterGenerateMode.SentToDialerInterviewIds:
                {
                    result = new SentToDialerInterviewIDsQuery(surveySID, stateGroupID);
                    break;
                }
                default:
                    {
                        throw new Exception(String.Format(
                           "Count for filter mode {0} is not calculated",
                           filterMode));
                    }
            }

            result.SelectClause = aggregate;

            return result;
        }
    }
}
