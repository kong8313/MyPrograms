using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class InterviewersTests : IntegrationTestBase<InterviewersImp>, IClassFixture<InterviewersImp>
    {
        private readonly BBCCQueries _bbccQueries = new();
        public InterviewersTests(InterviewersImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetInterviewersList_CreateNewInterviewer_CheckInterviewersDataAndInterviewersInList()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var testInterviewer = Fixture.GenerateNewTestPerson();

                var newInterviewerId = await Fixture.CreateNewInterviewer(Fixture.InterviewersService, testInterviewer);

                var newInterviewer = await Fixture.InterviewersService.GetInterviewer(newInterviewerId);

                AssertInterviewers(testInterviewer, newInterviewer);

                var interviewerFromListWithParameter = await Fixture.InterviewersService.GetAllInterviewers(newInterviewer.Name);

                Assert.NotEmpty(interviewerFromListWithParameter);
            }
        }

        [Fact]
        public async Task GetInterviewersListWithOdata_CorrectDataExpected()
        {
            
            var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1" },
                            new Interview() { Tag = "S1.I2" },
                            new Interview() { Tag = "S1.I3" }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag = "P1", Name = "TestPerson" + Guid.NewGuid(), TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Manual
                    },
                    new Person {
                        Tag = "P2", Name = "TestPerson" + Guid.NewGuid(), TaskChoice = TaskChoiceMode.Automatic
                    }
                ]
            }.CreateAsync(Fixture);
            
            await _bbccQueries.EmulateBBCCLogin(context.Persons["P1"].Id, context.Company.Id, surveySid: context.Surveys["S1"].SurveyId);
            
            var user = await Fixture.CreateUserContextWithCatiSuperviseInterviewersPermission(context);

            using (Fixture.CreateScope(user))
            {
                var person1 = context.Persons["P1"].Data;
                var person2 = context.Persons["P2"].Data;
                var survey = context.Surveys["S1"].Data;

                int top = 10;
                int skip = 0;
                string filter = null;
                string orderBy = null;
                var result = await Fixture.InterviewersService.GetInterviewersWithOdata(top, skip, orderBy, filter);

                Assert.True(result.TotalCount >= 2);
                Assert.True(result.Items.Count() >= 2);

                filter = $"Name eq '{person1.Name}'";
                result = await Fixture.InterviewersService.GetInterviewersWithOdata(top, skip, orderBy, filter);
                Assert.Single(result.Items);
                var interviewer1 = result.Items.Single();

                Assert.Equal(context.Persons["P1"].Id, interviewer1.Id);
                Assert.Equal(person1.Name, interviewer1.Name);
                Assert.Equal((int)person1.AgentType, (int)interviewer1.AgentType);
                Assert.Equal((int)person1.DialType, (int)interviewer1.DialType);
                Assert.False(interviewer1.IsLocked);
                Assert.True(interviewer1.LoggedIn);
                Assert.Equal(survey.ProjectId, interviewer1.ProjectId);
                Assert.Equal((int)TaskChoicePermissions.Manual, interviewer1.AllowedChoices);
                Assert.Equal((int)TaskChoiceMode.Choice, (int)interviewer1.AgentTaskChoiceMode);
                Assert.Equal($"[\"CATI Interviewers\"]", interviewer1.GroupNamesJson);

                filter = $"Name eq '{person2.Name}'";
                result = await Fixture.InterviewersService.GetInterviewersWithOdata(top, skip, orderBy, filter);
                Assert.Single(result.Items);
                var interviewer2 = result.Items.Single();

                Assert.Equal(context.Persons["P2"].Id, interviewer2.Id);
                Assert.Equal(person2.Name, interviewer2.Name);
                Assert.Equal((int)person2.AgentType, (int)interviewer2.AgentType);
                Assert.Equal((int)person2.DialType, (int)interviewer2.DialType);
                Assert.False(interviewer2.IsLocked);
                Assert.False(interviewer2.LoggedIn);
                Assert.Equal("", interviewer2.ProjectId);
                Assert.Equal((int)TaskChoiceMode.Automatic, (int)interviewer2.AgentTaskChoiceMode);
                Assert.Null(interviewer2.AllowedChoices);
                Assert.Equal($"[\"CATI Interviewers\"]", interviewer2.GroupNamesJson);
            }
        }

        private void AssertInterviewers(CreateInterviewerModel expectedInterviewerModel, GetInterviewerModel actualInterviewerModel)
        {
            Assert.Equal(expectedInterviewerModel.Name, actualInterviewerModel.Name);
            Assert.Equal(expectedInterviewerModel.Description, actualInterviewerModel.Description);
            Assert.Equal(expectedInterviewerModel.Location, actualInterviewerModel.Location);
            Assert.Equal(expectedInterviewerModel.DialType, actualInterviewerModel.DialType);
            Assert.Equal(expectedInterviewerModel.AgentType, actualInterviewerModel.AgentType);
            Assert.Equal(expectedInterviewerModel.TaskChoiceMode, actualInterviewerModel.TaskChoiceMode);
            Assert.Equal(expectedInterviewerModel.AssignmentListMode, actualInterviewerModel.AssignmentListMode);
        }
    }
}