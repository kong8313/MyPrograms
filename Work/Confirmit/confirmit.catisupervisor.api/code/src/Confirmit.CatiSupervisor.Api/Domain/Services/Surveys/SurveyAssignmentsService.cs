using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.SurveyDesign.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class SurveyAssignmentService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ActivityLogService _activityLogService;
        private readonly SurveyService _surveyService;
        private readonly AssignmentQueries _assignmentQueries;
        private readonly InterviewersQueries _interviewersQueries;
        private readonly PersonGroupQueries _personGroupQueries;

        public SurveyAssignmentService(AssignmentQueries assignmentQueries, IUserInfoProvider userInfoProvider, ActivityLogService activityLogService, SurveyService surveyService, InterviewersQueries interviewersQueries, PersonGroupQueries personGroupQueries)
        {
            _assignmentQueries = assignmentQueries;
            _userInfoProvider = userInfoProvider;
            _activityLogService = activityLogService;
            _surveyService = surveyService;
            _interviewersQueries = interviewersQueries;
            _personGroupQueries = personGroupQueries;
        }

        public async Task<IQueryable<SurveyAssignmentListItem>> GetSurveyAssignmentsAsync(string projectId, int callCenterId)
        {
            var survey = await _surveyService.TryGetSurveyForCallCenterAsync(projectId, callCenterId);

            return _assignmentQueries.GetSurveyAssignmentsAsync(survey.Sid, callCenterId);
        }

        public async Task AssignResourcesToSurvey(string projectId, List<int> personOrGroupIds, int callCenterId)
        {
            var survey = await _surveyService.TryGetSurveyForCallCenterAsync(projectId, callCenterId);

            var evt = new AddSurveyAssignmentsEvent(survey.Sid, projectId, personOrGroupIds);

            foreach (int resourceSid in personOrGroupIds)
            {
                await _assignmentQueries.AssignResourceToSurvey(survey.Sid, resourceSid, callCenterId);
            }

            await _activityLogService.SaveAsync(evt);
        }

        public async Task DeassignResourcesFromSurvey(string projectId, List<int> personOrGroupIds, int callCenterId)
        {
            var survey = await _surveyService.TryGetSurveyForCallCenterAsync(projectId, callCenterId);

            var evt = new RemoveSurveyAssignmentsEvent(survey.Sid, projectId, personOrGroupIds);

            foreach (int resourceId in personOrGroupIds)
            {
                await _assignmentQueries.DeassignResourceFromSurvey(survey.Sid, resourceId, callCenterId);
                await ClearResourceAutoSurvey(survey.Sid, resourceId, callCenterId);
            }

            await _activityLogService.SaveAsync(evt);
        }

        public async Task DeassignResourcesFromSurveyCalls(string projectId, List<int> personOrGroupIds, int callCenterId)
        {
            var survey = await _surveyService.TryGetSurveyForCallCenterAsync(projectId, callCenterId);

            var evt = new RemoveAssignmentFromSurveyCallsEvent(survey.Sid, projectId, personOrGroupIds);

            foreach (int resourceId in personOrGroupIds)
            {
                // Remove assignment of CATI person or person group from survey calls. Note: Does not delete assignment of this person(group) from this survey
                await _assignmentQueries.DeassignResourceFromSurveyCall(survey.Sid, resourceId, callCenterId);
                await ClearResourceAutoSurvey(survey.Sid, resourceId, callCenterId);
            }

            await _activityLogService.SaveAsync(evt);
        }

        public async Task ClearAssignments(string projectId, int callCenterId, bool surveyAssignmentsOnly = false)
        {
            var survey = await _surveyService.TryGetSurveyForCallCenterAsync(projectId, callCenterId);

            var assignments = await GetSurveyAssignmentsAsync(projectId, callCenterId);

            var personOrGroupIds = assignments.Where(a => a.AssignmentLevel == (int)AssignmentLevel.Survey).Select(a => a.PersonId).ToList();

            var evt = new RemoveAssignmentFromSurveyCallsEvent(survey.Sid, projectId, personOrGroupIds);

            await DeassignResourcesFromSurvey(projectId, personOrGroupIds, callCenterId);

            if (!surveyAssignmentsOnly)
            {
                var callPersonOrGroupIds = assignments.Where(a => a.AssignmentLevel == (int)AssignmentLevel.Call).Select(a => a.PersonId).ToList();
                await DeassignResourcesFromSurveyCalls(projectId, callPersonOrGroupIds, callCenterId);
            }

            await _activityLogService.SaveAsync(evt);
        }

        public async Task ClearResourceAutoSurvey(int surveyId, int resourceId, int callCenterId)
        {
            var personIds = await _interviewersQueries.GetInterviewersWithWrongAutomaticSurvey(_userInfoProvider.CompanyId, surveyId, resourceId, callCenterId);
            foreach (var personId in personIds)
            {
                await ClearAutomaticSurvey(personId);
            }
        }

        public async Task ClearAutomaticSurvey(int personId)
        {
            var person = await _interviewersQueries.GetByIdAsync(personId);
            person.AutomaticSurveyId = null;

            var evt = new ClearInterviewerAutomaticSurveyEvent(personId, person.Name);
            await _interviewersQueries.UpdateAsync(person);
            evt.Finish();
        }

        public async Task<List<AssignmentItem>> GetAssignmentItems(List<AssignmentItem> names, int callCenterId)
        {
            var result = new List<AssignmentItem>();
            const int batchSize = 1000;

            var batches = PartitionList(names, batchSize);

            foreach (var batch in batches)
            {
                var unknownNames = batch.Where(b => b.Type == null).Select(b => b.Name).ToList();
                var assignmentItemsDict = unknownNames.ToDictionary(name => name, b => (AssignmentItem)null, StringComparer.InvariantCultureIgnoreCase);

                var interviewers = await _interviewersQueries.GetInterviewersByNames(unknownNames, callCenterId);
                foreach (var interviewer in interviewers)
                {
                    assignmentItemsDict[interviewer.Name] = new AssignmentItem
                    {
                        Name = interviewer.Name,
                        Type = (int)AssignmentItemType.Interviewer,
                        Id = interviewer.Sid
                    };
                }

                var remainingNames = assignmentItemsDict
                    .Where(kvp => kvp.Value == null)
                    .Select(kvp => kvp.Key)
                    .ToList();

                if (remainingNames.Any())
                {
                    var groups = await _personGroupQueries.GetGroupsByNames(remainingNames);
                    foreach (var group in groups)
                    {
                        assignmentItemsDict[group.Name] = new AssignmentItem
                        {
                            Name = group.Name,
                            Type = (int)AssignmentItemType.Group,
                            Id = group.Sid
                        };
                    }
                }

                var interviewersNames = batch.Where(b => b.Type == (int)AssignmentItemType.Interviewer).Select(b => b.Name).ToList();
                var interviewersByName = await _interviewersQueries.GetInterviewersByNames(interviewersNames, callCenterId);
                var interviewersByNameDict = interviewersNames.ToDictionary(name => name, name => new AssignmentItem
                {
                    Name = name,
                    Type = (int)AssignmentItemType.Interviewer,
                }, StringComparer.InvariantCultureIgnoreCase);

                foreach (var interviewer in interviewersByName)
                {
                    interviewersByNameDict[interviewer.Name].Id = interviewer.Sid;
                }

                var groupsNames = batch.Where(b => b.Type == (int)AssignmentItemType.Group).Select(b => b.Name).ToList();
                var groupsByName = await _personGroupQueries.GetGroupsByNames(groupsNames);
                var groupsByNameDict = groupsNames.ToDictionary(name => name, name => new AssignmentItem
                {
                    Name = name,
                    Type = (int)AssignmentItemType.Group,
                }, StringComparer.InvariantCultureIgnoreCase);

                foreach (var group in groupsByName)
                {
                    groupsByNameDict[group.Name].Id = group.Sid;
                }

                result.AddRange(batch.Select(item => item.Type == (int)AssignmentItemType.Interviewer ? interviewersByNameDict[item.Name] : item.Type == (int)AssignmentItemType.Group ? groupsByNameDict[item.Name] :
                    assignmentItemsDict[item.Name] ?? new AssignmentItem
                    {
                        Name = item.Name,
                        Type = item.Type,
                        Id = null
                    }));
            }

            return result;
        }

        private static IEnumerable<List<T>> PartitionList<T>(IReadOnlyList<T> source, int size)
        {
            for (var i = 0; i < source.Count; i += size)
            {
                yield return source
                    .Skip(i)
                    .Take(size)
                    .ToList();
            }
        }
    }
}