using Confirmit.CatiSupervisor.Api.Common.Enums;
using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    /// <summary>
    /// All filter are based on template.
    /// this class presents this templates - default queries for all filter modes
    /// </summary>
    internal class DefaultQueries
    {
        private readonly int m_SurveySid;
        private readonly int m_StateGroupId;

        /// <summary>
        /// returns default query for filter mode
        /// </summary>
        /// <param name="mode">filter mode</param>
        /// <returns>default Query for this mode</returns>
        public BaseQuery this[FilterGenerateMode mode]
        {
            get
            {
                BaseQuery result;

                switch (mode)
                {
                    case FilterGenerateMode.ScheduledInterviews:
                        {
                            result = new ScheduledCallsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.SuspendedInterviews:
                        {
                            result = new SuspendedCallsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.AllInterviews:
                        {
                            result = new AllInterviewsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.SuspendedInterviewIds:
                        {
                            result = new SuspendedInterviewIDsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.ScheduledInterviewIds:
                        {
                            result = new ScheduledInterviewIDsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.AllInterviewIds:
                        {
                            result = new InterviewIDsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.AllInterviewStates:
                        {
                            result = new InterviewsStatesQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.HighPriorityInterviews:
                        {
                            result = new HighPriorityCallsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.HighPriorityInterviewIds:
                        {
                            result = new HighPriorityInterviewIDsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.SentToDialerInterviews:
                        {
                            result = new SentToDialerCallsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.SentToDialerInterviewIds:
                        {
                            result = new SentToDialerInterviewIDsQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    case FilterGenerateMode.CallsAvailableNow:
                        {
                            result = new CallsAvailableNowQuery(m_SurveySid, m_StateGroupId);
                            break;
                        }
                    default:
                        {
                            throw new IndexOutOfRangeException($"Filter mode {mode} is not processed");
                        }
                }

                return result;
            }
        }

        public DefaultQueries(int surveySID, int stateGroupId)
        {
            m_SurveySid = surveySID;
            m_StateGroupId = stateGroupId;
        }
    }
}