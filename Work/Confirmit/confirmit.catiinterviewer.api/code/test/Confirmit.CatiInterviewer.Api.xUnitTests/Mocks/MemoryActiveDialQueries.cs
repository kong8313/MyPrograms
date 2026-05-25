using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryActiveDialQueries : IActiveDialQueries
    {
        private readonly TestContext _context;
        private readonly ITimeService _timeService;
        private readonly MemoryCallQueries _callQueries;

        public List<ActiveDial> ActiveDialLists = new List<ActiveDial>();
        public List<(ActiveDial Dial, DateTime FinishTime, CallCompleteStatus Status)> Histories = new List<(ActiveDial, DateTime, CallCompleteStatus)>();

        public MemoryActiveDialQueries(TestContext context, ITimeService timeService, MemoryCallQueries callQueries)
        {
            _context = context;
            _timeService = timeService;
            this._callQueries = callQueries;
        }

        public Task<ActiveDial> TryGetById(int companyId, long dialId)
        {
            if (companyId != _context.Company.Id) return Task.FromResult((ActiveDial)null);

            var activeDial = ActiveDialLists.SingleOrDefault(x => x.Id == dialId);
            return Task.FromResult(activeDial);
        }

        public Task<ActiveDial> TryGetByCallId(int companyId, int callId)
        {
            return companyId != _context.Company.Id
                ? Task.FromResult((ActiveDial)null)
                : Task.FromResult(ActiveDialLists.FirstOrDefault(x => x.CallId == callId));
        }

        public Task<ActiveDial> TryGetByTransferId(int companyId, string transferId)
        {
            if (companyId != _context.Company.Id) return Task.FromResult((ActiveDial)null);

            var activeDial = ActiveDialLists.SingleOrDefault(x => x.TransferId == transferId);
            return Task.FromResult(activeDial);
        }

        internal async Task<ActiveDial> CreateInboundDial(string dialerTag, string interviewTag, string cliNumber = null)
        {
            var dialer = _context.Dialers[dialerTag];
            var interview = _context.Interviews[interviewTag];

            var call = await _callQueries.GetAsync(_context.Company.Id, interview.Survey.SurveyId, interview.Id);

            var dial = new ActiveDial()
            {
                Id = TestDataExtensions.GetNextId(_context),
                Type = CallTypes.Inbound,
                DialerId = dialer.Id,
                StartTime = _timeService.GetUtcNow(),
                AnswerTime = null,
                InboundCallId = Guid.NewGuid().ToString(),
                InitialSurveyId = interview.Survey.SurveyId,
                State = interview.Survey.Data.DialingMode == DialingMode.Predictive ? DialState.Queueing : DialState.Pending,
                SurveyId = interview.Survey.SurveyId,
                CampaignId = Converter.ProjectId2CampaingId(interview.Survey.ProjectId),
                InterviewId = interview.Id,
                CallId = call.Id,
                MainPersonId = 0,
                DialerTelephoneNumber = "11-22",
                JsonTransferState = null,
            };

            ActiveDialLists.Add(dial);

            call.ActiveDialId = dial.Id;

            return dial;
        }

        public Task<ActiveDial> TryGetByInboundCallId(int companyId, string inboundCallId)
        {
            throw new NotImplementedException();
        }

        private void RemoveReferencesInCalls(ActiveDial dial)
        {
            foreach (var call in _callQueries.Calls.Values.Where(x => x.ActiveDialId == dial.Id))
            {
                call.ActiveDialId = 0;
            }
        }

        private void UpdateReferencesIntoCalls(ActiveDial dial)
        {
            RemoveReferencesInCalls(dial);

            foreach (var call in _callQueries.Calls.Values.Where(x => x.Id == dial.CallId))
            {
                call.ActiveDialId = dial.Id;
            }
        }

        public Task<ActiveDial> Insert(int companyId, ActiveDial activeDial)
        {
            if (companyId != _context.Company.Id) return Task.FromResult((ActiveDial)null);

            activeDial.Id = TestDataExtensions.GetNextId(_context);
            activeDial.StartTime = _timeService.GetUtcNow();

            ActiveDialLists.Add(activeDial);
            UpdateReferencesIntoCalls(activeDial);

            return Task.FromResult(activeDial);
        }

        public Task<IEnumerable<ActiveDial>> InsertOutboundBatch(int companyId, int dialerId, DialState state, int surveyId, long campaignId,
            DataTable interviewIdsTable)
        {
            throw new NotImplementedException();
        }

        public Task Update(int companyId, ActiveDial activeDial)
        {
            if (companyId != _context.Company.Id) return Task.CompletedTask;

            var dialToUpdate = ActiveDialLists.FirstOrDefault(x => x.Id == activeDial.Id);

            if (dialToUpdate != null)
            {
                ActiveDialLists.Remove(dialToUpdate);
            }

            ActiveDialLists.Add(activeDial);
            UpdateReferencesIntoCalls(activeDial);

            return Task.CompletedTask;
        }

        public Task Delete(int companyId, long id, CallCompleteStatus callCompleteStatus, CallOutcomeData callOutcomeData = null)
        {
            if (companyId != _context.Company.Id) return Task.CompletedTask;

            var dialToDelete = ActiveDialLists.FirstOrDefault(x => x.Id == (int)id);

            if (dialToDelete != null)
            {
                ActiveDialLists.Remove(dialToDelete);
                RemoveReferencesInCalls(dialToDelete);
                Histories.Add((dialToDelete, _timeService.GetUtcNow(), callCompleteStatus));
            }

            return Task.CompletedTask;
        }

        public Task CreateInboundDialHistory(int companyId, ActiveDial dial, DialOperationType operation)
        {
            return Task.CompletedTask;
        }
    }
}
