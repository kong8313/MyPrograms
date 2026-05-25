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
using Xunit;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    /// <summary>
    /// These tests modify the 'Console.ManualDialTypeSelection' setting, which may cause other tests to fail randomly.
    /// Therefore, they should be run in a separate test class with the DialerSpecificTests collection on a dedicated
    /// company named 'TestCompany(TelephonyTests)'.
    /// </summary>
    [Collection(TestCollections.DialerSpecificTests)]
    public class SelectTaskChoiceCommandNotParallelTests  : IntegrationTestBase<SelectTaskChoiceCommandFixture>, IClassFixture<SelectTaskChoiceCommandFixture>
    {
        private readonly DialerSpecificTestsCollectionFixture _companyNameFixture;
        
        private static SharedSurvey Survey1 = new();
        
        public SelectTaskChoiceCommandNotParallelTests(SelectTaskChoiceCommandFixture fixture, ITestOutputHelper outputHelper, DialerSpecificTestsCollectionFixture companyNameFixture) : base(outputHelper, fixture)
        {
            _companyNameFixture = companyNameFixture;
        }
        
        [Fact]
        public async Task SelectDialTypeAndEnforceManualForCellphoneAreEnabled_DatabaseIsUpdated()
        {
            var context = await new TestData
            {
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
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
                Persons = new[] { new Person
                    {
                        Tag = "P1", 
                        DialType = DialType.Automatic,
                        TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual
                    } 
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Console.ManualDialTypeSelection", true },
                    { "Console.EnforceManualSelectionForCellPhonePerson", true }
                }
            }.CreateAsync(Fixture);

            //todo: remove this when we fix issue with ressetting settings
            //manually set settings because somehow they are resetted during survey launch
            var repo = Fixture.ServiceProvider.GetService<SystemSettingRepository>();
            repo.SetSystemSettingsForCompany("Console.ManualDialTypeSelection", "True" ,context.Company.Id);
            repo.SetSystemSettingsForCompany("Console.EnforceManualSelectionForCellPhonePerson", "True", context.Company.Id);
            
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                try
                {
                    var api = scope.GetService<IInterviewerApi>();
                    await api.WaitSelectingDialTypeStateAsync();

                    await api.Commands().SelectDialTypeAsync(DialType.Manual);
                    await api.WaitSelectingInterviewStateAsync();

                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.Manual);
                    await CheckDialTypeIdInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        DialType.Manual);
                }
                finally
                {
                    var db = scope.GetService<DataBaseQueries>();
                    await db.RemoveSettingAsync(context.Company.Id, "Console.ManualDialTypeSelection");
                    await db.RemoveSettingAsync(context.Company.Id, "Console.EnforceManualSelectionForCellPhonePerson");
                }
            }
        }
        
        [Fact]
        public async Task EnforceManualForCellphoneAreEnabled_SurveySelection_ManualTaskChoiceIsUpdatedCorrectly()
        {
            var context = await new TestData
            {
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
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
                Persons = new[] { new Person
                    {
                        Tag = "P1", 
                        DialType = DialType.Automatic,
                        TaskChoice = TaskChoiceMode.SurveyAssignment
                    } 
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Console.ManualDialTypeSelection", true },
                    { "Console.EnforceManualSelectionForCellPhonePerson", true }
                }
            }.CreateAsync(Fixture);

            //todo: remove this when we fix issue with ressetting settings
            //manually set settings because somehow they are resetted during survey launch
            var repo = Fixture.ServiceProvider.GetService<SystemSettingRepository>();
            repo.SetSystemSettingsForCompany("Console.ManualDialTypeSelection", "True" ,context.Company.Id);
            repo.SetSystemSettingsForCompany("Console.EnforceManualSelectionForCellPhonePerson", "True", context.Company.Id);
            
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                try
                {
                    var api = scope.GetService<IInterviewerApi>();
                    await api.WaitSelectingDialTypeStateAsync();

                    await api.Commands().SelectDialTypeAsync(DialType.Manual);
                    await api.WaitSelectingInterviewStateAsync();

                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.Manual);

                    await api.Commands().UpdateTaskChoiceIntentAsync(true);
                    await api.WaitSelectingDialTypeStateAsync();

                    await api.Commands().SelectDialTypeAsync(DialType.Automatic);
                    await api.WaitSelectingSurveyStateAsync();

                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.SurveyAssignment);

                    await api.Commands().UpdateTaskChoiceIntentAsync(true);
                    await api.Commands().SelectDialTypeAsync(DialType.Manual);
                    await api.WaitSelectingInterviewStateAsync();
                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.Manual);
                    await api.PutIntentsLogoutAsync();
                    await api.WaitLoggedOutStateAsync();
                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.SurveyAssignment);
                }
                finally
                {
                    var db = scope.GetService<DataBaseQueries>();
                    await db.RemoveSettingAsync(context.Company.Id, "Console.ManualDialTypeSelection");
                    await db.RemoveSettingAsync(context.Company.Id, "Console.EnforceManualSelectionForCellPhonePerson");
                }
            }
        }
        
        [Fact]
        public async Task EnforceManualForCellphoneAreEnabled_ManualTaskChoiceIsUpdatedCorrectly_After2ConsecutiveLogins()
        {
            var context = await new TestData
            {
                Company = new Company() { Name = _companyNameFixture.TestCompanyName },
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
                Persons = new[] { new Person
                    {
                        Tag = "P1", 
                        DialType = DialType.Automatic,
                        TaskChoice = TaskChoiceMode.SurveyAssignment
                    } 
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Console.ManualDialTypeSelection", true },
                    { "Console.EnforceManualSelectionForCellPhonePerson", true }
                }
            }.CreateAsync(Fixture);

            //todo: remove this when we fix issue with ressetting settings
            //manually set settings because somehow they are resetted during survey launch
            var repo = Fixture.ServiceProvider.GetService<SystemSettingRepository>();
            repo.SetSystemSettingsForCompany("Console.ManualDialTypeSelection", "True" ,context.Company.Id);
            repo.SetSystemSettingsForCompany("Console.EnforceManualSelectionForCellPhonePerson", "True", context.Company.Id);
            
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                try
                {
                    var api = scope.GetService<IInterviewerApi>();
                    await api.WaitSelectingDialTypeStateAsync();

                    await api.Commands().SelectDialTypeAsync(DialType.Manual);
                    await api.WaitSelectingInterviewStateAsync();
                    var authData = new AuthData()
                    {
                        CompanyAlias = context.Company.Data.Name, Login = context.Persons["P1"].Data.Name,
                        Password = context.Persons["P1"].Data.Password, StationId = null
                    };

                    var authResponse = await api.AuthAsync(authData);
                    Assert.Equal(HttpStatusCode.OK, authResponse.StatusCode);
                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.Manual);
                    await api.PutIntentsLogoutAsync();
                    await api.WaitLoggedOutStateAsync();
                    await Fixture.CheckManualSelectionValueInBvPersonAsync(context.Company.Id, context.Persons["P1"].Id,
                        TaskChoiceMode.SurveyAssignment);
                }
                finally
                {
                    var db = scope.GetService<DataBaseQueries>();
                    await db.RemoveSettingAsync(context.Company.Id, "Console.ManualDialTypeSelection");
                    await db.RemoveSettingAsync(context.Company.Id, "Console.EnforceManualSelectionForCellPhonePerson");
                }
            }
        }

        private async Task CheckDialTypeIdInBvPersonAsync(int companyId, int personId, DialType expectedValue)
        {
            using (var cn = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId)))
            {
                await cn.OpenAsync();

                const string cmdText = "SELECT [DialTypeId] FROM [BvPerson] WHERE [SID] = @PersonSID";

                var cmd = new SqlCommand(cmdText, cn);
                cmd.Parameters.AddWithValue("@PersonSID", personId);
                var actualValue = await cmd.ExecuteScalarAsync();
                Assert.Equal((byte)expectedValue, actualValue);
            }
        }
    }
}