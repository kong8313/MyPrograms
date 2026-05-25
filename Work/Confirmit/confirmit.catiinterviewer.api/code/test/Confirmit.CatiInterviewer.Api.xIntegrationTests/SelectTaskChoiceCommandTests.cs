using System.Collections.Generic;
using System.Net;
using Microsoft.Data.SqlClient;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using xRetry;
using Xunit;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class SelectTaskChoiceCommandTests : IntegrationTestBase<SelectTaskChoiceCommandFixture>, IClassFixture<SelectTaskChoiceCommandFixture>
    {
        public SelectTaskChoiceCommandTests(SelectTaskChoiceCommandFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        private static SharedSurvey Survey1 = new();
        private static SharedSurvey Survey2 = new();

        [Fact]
        public async Task PersonWithTaskChoice_SelectTaskChoiceAutomatic_InterviewStarts()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"}
                        }
                    }
                },
                // Needed to set TaskChoice = TaskChoiceMode.Choice to update db with TaskChoicePermissions
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingTaskChoiceStateAsync();

                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.Automatic);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
            }
        }

        [Fact]
        public async Task PersonWithTaskChoice_SelectTaskChoiceManual_BVPersonUpdated()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingTaskChoiceStateAsync();

                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.Manual);

                await api.WaitSelectingInterviewStateAsync();

                var projectId = context.Surveys["S1"].ProjectId;
                var interviewId = context.Interviews["S1.I2"].Id;
                await api.Commands().SelectInterviewAsync(projectId, interviewId);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);

                await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id, TaskChoiceMode.Manual);
            }
        }

        [Fact]
        public async Task PersonWithTaskChoice_SelectSurveyAssignment_CompleteInterview_SelectAutomatic_InterviewStarts()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                // Needed to set TaskChoice = TaskChoiceMode.Choice to update db with TaskChoicePermissions
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingTaskChoiceStateAsync();

                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment);

                await api.WaitSelectingSurveyStateAsync();

                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);

                await api.WaitInterviewingStateAsync();

                await api.Commands().UpdateTaskChoiceIntentAsync(true);
                await api.Commands().CompleteInterviewAsync();

                await api.WaitSelectingTaskChoiceStateAsync();

                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.Automatic);

                await api.WaitInterviewingStateAsync();
            }
        }

        [Fact]
        public async Task PersonWithTaskChoice_SelectSurveyAssignment_CompleteInterview_SelectSurveyAssignment_InterviewStarts()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                        }
                    },
                    new Survey(Survey2)
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1"},
                        }
                    }
                },
                Persons = new[]
                {
                    new Person()
                    {
                        Tag = "P1", TaskChoice = TaskChoiceMode.Choice,
                        TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual
                    }
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingTaskChoiceStateAsync();

                // the first time select survey assignment and choose first survey
                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment);
                await api.WaitSelectingSurveyStateAsync();

                await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                await api.Commands().UpdateTaskChoiceIntentAsync(true);
                await api.Commands().CompleteInterviewAsync();

                await api.WaitSelectingTaskChoiceStateAsync();

                // the second time select survey assignment and choose second survey
                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment);
                await api.WaitSelectingSurveyStateAsync();

                await api.Commands().SelectSurveyAsync(context.Surveys["S2"].ProjectId);
                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);
            }
        }
    }
}