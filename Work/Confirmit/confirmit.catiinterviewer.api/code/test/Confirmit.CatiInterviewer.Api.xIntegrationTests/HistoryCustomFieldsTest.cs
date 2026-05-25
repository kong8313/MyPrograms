using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

//this test needs to be run on isolated company so other tests do not change call history custom fields
[Collection(TestCollections.IsolatedTests)]
public class HistoryCustomFieldsTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    private readonly IsolatedTestCompanyCollectionFixture _companyNameFixture;

    public HistoryCustomFieldsTest(ITestOutputHelper outputHelper, FixtureImp fixture, IsolatedTestCompanyCollectionFixture companyNameFixture) :
        base(outputHelper, fixture)
    {
        _companyNameFixture = companyNameFixture;
    }

    [Fact]
    public async Task ChangeCustomHistoryFields_CompleteInterview_CustomFieldsAddedToHistoryRecord()
    {
        var context = await new TestData
        {
            Company = new Company() { Name = _companyNameFixture.TestCompanyName, Isolated = true },
            Surveys = new[]
            {
                new Survey
                {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[]
                    {
                        new Interview
                        {
                            Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                            Data = "testQuestion=1,testQuestion3=1"
                        },
                        new Interview
                        {
                            Tag = "S1.I2", RespondentName = "TestRespondent2"
                        },
                    },
                    Questions =
                    [
                        new SingleQuestion
                        {
                            Name = "testQuestion",
                            Precodes = "1,2"
                        },
                        new SingleQuestion
                        {
                            Name = "testQuestion2",
                            Precodes = "1,2"
                        },
                        new SingleQuestion
                        {
                            Name = "testQuestion3",
                            Precodes = "1,2"
                        },
                    ],
                    SearchableFields = "testQuestion"
                }
            },
            Persons = new[]
            {
                new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Automatic },
            }
        }.CreateAsync(Fixture);

        using (var supervisorScope = Fixture.CreateScope(await Fixture.CreateSupervisorScopeAsync(context)))
        {
            var supervisorService = supervisorScope.GetService<ISupervisorClient>();
            var response = await supervisorService.SetCallHistoryCustomFields(new List<CallHistoryCustomField>()
            {
                new CallHistoryCustomField
                {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "testQuestion",
                    DisplayName = "testQuestion",
                    Description = "testQuestion",
                    IsActive = true,
                },
                new CallHistoryCustomField
                {
                    Id = 2,
                    SourceTable = CallHistoryCustomFieldSourceTable.Response,
                    SourceFieldName = "testQuestion2",
                    DisplayName = "testQuestion2",
                    Description = "testQuestion2",
                    IsActive = true,
                },
                new CallHistoryCustomField
                {
                    Id = 3,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "testQuestion3",
                    DisplayName = "testQuestion3",
                    Description = "testQuestion3",
                    IsActive = false,
                },
                new CallHistoryCustomField
                {
                    Id = 4,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "NonExistentFieldName",
                    DisplayName = "NonExistentField",
                    Description = "Field that does not exist in database",
                    IsActive = true,
                }
            });
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
        {
            var iInterviewerApi = scope.GetService<IInterviewerApi>();
            var firstInterview = context.Interviews["S1.I1"];

            await iInterviewerApi.WaitInterviewingStateAsync();

            await UpdateResponse(scope, context.Surveys["S1"].ProjectId, firstInterview.Id, "testQuestion2", "2");

            await iInterviewerApi.PutIntentsLogoutAsync();
            await iInterviewerApi.Commands().CompleteInterviewAsync();
            await iInterviewerApi.WaitLoggedOutStateAsync();


            await WaitHistoryRecord(scope, context.Company.Id, context.Surveys["S1"].SurveyId, firstInterview.Id);
            
            await CheckHistoryCustomField(scope, context.Company.Id, context.Surveys["S1"].SurveyId, firstInterview.Id, "Custom1", "1");
            await CheckHistoryCustomField(scope, context.Company.Id, context.Surveys["S1"].SurveyId, firstInterview.Id, "Custom2", "2");
            await CheckHistoryCustomFieldIsNullOrEmpty(scope, context.Company.Id, context.Surveys["S1"].SurveyId, firstInterview.Id, "Custom3");
            await CheckHistoryCustomFieldIsNullOrEmpty(scope, context.Company.Id, context.Surveys["S1"].SurveyId, firstInterview.Id, "Custom4");
        }
    }

    private static async Task UpdateResponse(IServiceScope scope, string projectId, int interviewId, string fieldName, string response)
    {
        await scope.GetService<DataBaseQueries>()
            .SetResponseInSurveyInterviewAsync(projectId, interviewId, fieldName, response);
    }

    private static async Task CheckHistoryCustomField(IServiceScope scope, int companyId, int surveyId, int interviewId, string fieldName,
        string expectedResponse)
    {
        var actualResponse = await scope.GetService<DataBaseQueries>()
            .GetResponseInSurveyInterviewAsync(companyId, interviewId, surveyId, fieldName);
        Assert.Equal(expectedResponse, actualResponse);
    }

    private static async Task WaitHistoryRecord(IServiceScope scope, int companyId, int surveyId, int interviewId)
    {
        var stopWatch = Stopwatch.StartNew();
        while (stopWatch.Elapsed < TimeSpan.FromMinutes(1))
        {
            if (await scope.GetService<DataBaseQueries>().CheckHistoryRecordExists(companyId, interviewId, surveyId) > 0)
                break;

            await Task.Delay(1000);
        }
    }

    private static async Task CheckHistoryCustomFieldIsNullOrEmpty(IServiceScope scope, int companyId, int surveyId, int interviewId,
        string fieldName)
    {
        var actualResponse = await scope.GetService<DataBaseQueries>()
            .GetResponseInSurveyInterviewAsync(companyId, interviewId, surveyId, fieldName);
        Assert.Null(actualResponse);
    }
}