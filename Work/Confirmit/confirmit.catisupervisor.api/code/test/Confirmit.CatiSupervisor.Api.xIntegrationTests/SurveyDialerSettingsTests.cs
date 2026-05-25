using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Xunit;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

[Collection(TestCollections.SystemSettingsSpecificTests)]
public class SurveyDialerSettingsTests : IntegrationTestBase<SurveyDialerSettingsFixture>, IClassFixture<SurveyDialerSettingsFixture>
{
    public SurveyDialerSettingsTests(ITestOutputHelper outputHelper, SurveyDialerSettingsFixture fixture) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task GetSurveyDialerSettings_UpdateAndResetSettings_CorrectData()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1"
                }
            ],
            SystemSettings = new Dictionary<string, object>() {
                {
                    "Dialer.DefaultSurveyParameters",
                    "<?xml version=\"1.0\" encoding=\"utf-16\"?><DialerSurveyParameters xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><DialerParameter><Id>AbandonRate</Id><Name>Abandon Call Target Percentage Rate</Name><Type>System.String</Type><Value>1.0</Value></DialerParameter><DialerParameter><Id>RNAtimeout</Id><Name>Ring No Answer Timeout in seconds</Name><Type>System.Int32</Type><Value>20</Value></DialerParameter><DialerParameter><Id>AnsMachineDetect</Id><Name>Answer Machine Detection</Name><Type>System.Boolean</Type><Value>True</Value></DialerParameter><DialerParameter><Id>CallProgressToneDetection</Id><Name>Call Progress Tone Detection</Name><Type>System.Boolean</Type><Value>True</Value></DialerParameter><DialerParameter><Id>AbandonMessageName</Id><Name>Abandon Message Name</Name><Type>System.String</Type><Value>ABANDON</Value></DialerParameter><DialerParameter><Id>CTIName</Id><Name>CTI Name is an optional parameter to specify the default CTI name</Name><Type>System.String</Type><Value /></DialerParameter><DialerParameter><Id>CLI</Id><Name>Calling Line Identity value can be \"allowed\", \"blocked\", or a number to display.</Name><Type>System.String</Type><Value>allowed</Value></DialerParameter><DialerParameter><Id>AnsMachineAudioMessageUrl</Id><Name>Answer Machine Audio Message URL</Name><Type>System.String</Type><Value /></DialerParameter></DialerSurveyParameters>"
                }
            },
            Dialers = [new PredictiveDialer() { Tag = "D1" }],
            Company = Fixture.GetCompanyWithDialer()
        }.CreateAsync(Fixture);

        var databaseContext = CatiDatabaseContextFactory.Create(context.Company.Id);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var projectId = context.Surveys["S1"].Data.ProjectId;

            await Fixture.SurveyDialerSettingsService.ResetDialerParameters(projectId); //reset parameters because initially they are empty

            var res = await Fixture.SurveyDialerSettingsService.GetDialerSettings(projectId);
            var initialSurvey = databaseContext.BvSurvey.Single(x => x.Name == projectId);
            Assert.Equal(initialSurvey.InboundCallBehavior, (byte)res.InboundSurveyBehavior);
            Assert.Equal(initialSurvey.ExternalTransferType, (byte)res.ExternalTransferType);
            Assert.Equal(initialSurvey.InternalTransferType, (byte)res.InternalTransferType);
            var initialDialerParameters = DialerParametersSerializer.DeserializeDialerParameters(initialSurvey.DialerParameters).ToArray();
            AssertDialerParametersAreEqual(initialDialerParameters, res.DialerParameters);

            var patchDialerSettings = new PatchSurveyDialerSettings() {
                ExternalTransferType = ExternalTransferType.Cold,
                InternalTransferType = InternalTransferType.Cold,
                InboundSurveyBehavior = InboundSurveyBehavior.CreateOnly,
                DialerParameters =
                [
                    new PatchDialerParameter() { Id = "AbandonRate", Value = "2.0" },
                    new PatchDialerParameter() { Id = "RNAtimeout", Value = "30" },
                    new PatchDialerParameter() { Id = "AnsMachineDetect", Value = "False" },
                    new PatchDialerParameter() { Id = "CallProgressToneDetection", Value = "False" },
                    new PatchDialerParameter() { Id = "AbandonMessageName", Value = "123" },
                    new PatchDialerParameter() { Id = "CTIName", Value = "321" },
                    new PatchDialerParameter() { Id = "CLI", Value = "blocked" },
                    new PatchDialerParameter() { Id = "AnsMachineAudioMessageUrl", Value = "123" }
                ]
            };

            var response = await Fixture.SurveyDialerSettingsService.PatchDialerSettings(projectId, patchDialerSettings);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            res = await Fixture.SurveyDialerSettingsService.GetDialerSettings(projectId);
            Assert.Equal(InboundSurveyBehavior.CreateOnly, res.InboundSurveyBehavior);
            Assert.Equal(ExternalTransferType.Cold, res.ExternalTransferType);
            Assert.Equal(InternalTransferType.Cold, res.InternalTransferType);
            Assert.Equal("2.0", res.DialerParameters.Single(x => x.Id == "AbandonRate").Value);
            Assert.Equal("30", res.DialerParameters.Single(x => x.Id == "RNAtimeout").Value);
            Assert.Equal("False", res.DialerParameters.Single(x => x.Id == "AnsMachineDetect").Value);
            Assert.Equal("False", res.DialerParameters.Single(x => x.Id == "CallProgressToneDetection").Value);
            Assert.Equal("123", res.DialerParameters.Single(x => x.Id == "AbandonMessageName").Value);
            Assert.Equal("321", res.DialerParameters.Single(x => x.Id == "CTIName").Value);
            Assert.Equal("blocked", res.DialerParameters.Single(x => x.Id == "CLI").Value);
            Assert.Equal("123", res.DialerParameters.Single(x => x.Id == "AnsMachineAudioMessageUrl").Value);


            response = await Fixture.SurveyDialerSettingsService.ResetDialerParameters(projectId); //check resetting back to initial values
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            res = await Fixture.SurveyDialerSettingsService.GetDialerSettings(projectId);
            AssertDialerParametersAreEqual(initialDialerParameters, res.DialerParameters);
        }
    }


    private void AssertDialerParametersAreEqual(DialerParameter[] expected, DialerParameter[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);

        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Id, actual[i].Id);
            Assert.Equal(expected[i].Name, actual[i].Name);
            Assert.Equal(expected[i].Description, actual[i].Description);
            Assert.Equal(expected[i].Type, actual[i].Type);
            Assert.Equal(expected[i].Value, actual[i].Value);
        }
    }
}