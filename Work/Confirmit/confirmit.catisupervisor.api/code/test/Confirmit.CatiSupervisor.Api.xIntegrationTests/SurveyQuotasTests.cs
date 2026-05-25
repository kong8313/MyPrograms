using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Confirmit.SurveyDesign.Model.Quotas;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Xunit;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyQuotasTests : IntegrationTestBase<SurveyQuotasFixture>, IClassFixture<SurveyQuotasFixture>
{
    public SurveyQuotasTests(ITestOutputHelper outputHelper, SurveyQuotasFixture fixture) : base(outputHelper, fixture)
    {
    }
    private readonly Survey SharedSurvey = new Survey()
    {
        Tag = "S1",
        Open = true,
        Questions =
        [
            new SingleQuestion() { Name = "q1", Precodes = "1,2", EntityId = "q1" },
                        new SingleQuestion() { Name = "q2", Precodes = "1,2", EntityId = "q1" }
        ],
        Quotas =
        [
            new QuotaData() {
                            Id = 1, Name = "quota_1", Fields = ["q1", "q2"],
                            Cells =
                            [
                                new CellData() { Id = 1, Values = "q1=1,q2=1", Limit = 10, Counter = 0, Priority = QuotaLimitPriority.High },
                                new CellData() { Id = 2, Values = "q1=1,q2=2", Limit = 10, Counter = 0, Priority = QuotaLimitPriority.High },
                                new CellData() { Id = 3, Values = "q1=2,q2=1", Limit = 10, Counter = 0, Priority = QuotaLimitPriority.High },
                                new CellData() { Id = 4, Values = "q1=2,q2=2", Limit = 10, Counter = 0, Priority = QuotaLimitPriority.High }
                            ]
            }
        ]
    };

    [Fact]
    public async Task GetQuotas_UpdateClusterQuota_ResetClusterQuota_CorrectInfoEpected()
    {
        var context = await new TestData
        {
            Surveys =
            [
                SharedSurvey
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var res = await Fixture.QuotasService.GetQuotas(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var quotas = res.Content.ToList();
            Assert.Single(quotas);
            Assert.Equal(1, quotas[0].Id);
            Assert.Equal("quota_1", quotas[0].Name);

            var resClusteringParameters = await Fixture.QuotasService.GetQuotaClusteringParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, resClusteringParameters.StatusCode);
            var clusteringParameters = resClusteringParameters.Content;
            Assert.Null(clusteringParameters.QuotaName);
            Assert.Equal(0, clusteringParameters.Threshold);

            var resUpdate = await Fixture.QuotasService.UpdateQuotaClusteringParameters(context.Surveys["S1"].ProjectId, new QuotaClusteringParameters() { QuotaName = "q_123", Threshold = 10 });
            Assert.Equal(HttpStatusCode.BadRequest, resUpdate.StatusCode);

            resUpdate = await Fixture.QuotasService.UpdateQuotaClusteringParameters(context.Surveys["S1"].ProjectId, new QuotaClusteringParameters() { QuotaName = "quota_1", Threshold = -10 });
            Assert.Equal(HttpStatusCode.BadRequest, resUpdate.StatusCode);

            resUpdate = await Fixture.QuotasService.UpdateQuotaClusteringParameters(context.Surveys["S1"].ProjectId, new QuotaClusteringParameters() { QuotaName = "quota_1", Threshold = 10 });
            Assert.Equal(HttpStatusCode.NoContent, resUpdate.StatusCode);

            resClusteringParameters = await Fixture.QuotasService.GetQuotaClusteringParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, resClusteringParameters.StatusCode);
            clusteringParameters = resClusteringParameters.Content;
            Assert.Equal("quota_1", clusteringParameters.QuotaName);
            Assert.Equal(10, clusteringParameters.Threshold);

            var resDelete = await Fixture.QuotasService.ResetQuotaClusteringParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.NoContent, resDelete.StatusCode);

            resClusteringParameters = await Fixture.QuotasService.GetQuotaClusteringParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, resClusteringParameters.StatusCode);
            clusteringParameters = resClusteringParameters.Content;
            Assert.Null(clusteringParameters.QuotaName);
            Assert.Equal(0, clusteringParameters.Threshold);
        }
    }
    [Fact]
    public async Task GetQuotasBalancingParameters_Update_Reset_CorrectConfigurationEpected()
    {
        var context = await new TestData
        {
            Surveys =
            [
                SharedSurvey
            ]
        }.CreateAsync(Fixture);

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            // Check that get settings response has correct and default values
            var res = await Fixture.QuotasService.GetQuotaBalancingParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var quotaParameters = res.Content;

            Assert.Equal(1, quotaParameters.Quotas[0].QuotaId);
            Assert.Equal("quota_1", quotaParameters.Quotas[0].QuotaName);
            Assert.Contains("q1,q2", string.Join(',', quotaParameters.Quotas[0].QuotaFieldIds));
            Assert.False(quotaParameters.Quotas[0].IsEnabled);

            Assert.Equal("q1", quotaParameters.Fields[0].FieldId);
            Assert.Equal("q1", quotaParameters.Fields[0].FieldName);
            Assert.False(quotaParameters.Fields[0].IsEnabled);

            Assert.Equal("q2", quotaParameters.Fields[1].FieldId);
            Assert.Equal("q2", quotaParameters.Fields[1].FieldName);
            Assert.False(quotaParameters.Fields[1].IsEnabled);

            Assert.Equal(500, quotaParameters.PromotionPriority);
            Assert.Equal(10, quotaParameters.PromotionThreshold);

            quotaParameters.Quotas[0].IsEnabled = true;
            foreach (var field in quotaParameters.Fields)
            {
                field.IsEnabled = true;
            }

            // Check that negative PromotionThreshold generates BadRequest
            quotaParameters.PromotionThreshold = -20;
            quotaParameters.PromotionPriority = 600;

            var resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, new QuotaBalancingConfiguration());
            Assert.Equal(HttpStatusCode.BadRequest, resUpdate.StatusCode);

            // Check that negative PromotionPriority generates BadRequest
            quotaParameters.PromotionThreshold = 20;
            quotaParameters.PromotionPriority = -600;

            resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, quotaParameters);
            Assert.Equal(HttpStatusCode.BadRequest, resUpdate.StatusCode);

            quotaParameters.PromotionThreshold = 20;
            quotaParameters.PromotionPriority = 600;

            // Check that wrong project id generates Forbidden
            resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters("wrong project id", quotaParameters);
            Assert.Equal(HttpStatusCode.Forbidden, resUpdate.StatusCode);

            var oldFields = quotaParameters.Fields;
            var extendedFields = quotaParameters.Fields.ToList();
            extendedFields.Add(new QuotaBalancingConfiguration.Field { FieldId = "q3", FieldName = "q4", IsEnabled = true });
            quotaParameters.Fields = extendedFields.ToArray();

            // Check that wrong FieldId and FieldName generates BadRequest
            resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, quotaParameters);
            Assert.Equal(HttpStatusCode.BadRequest, resUpdate.StatusCode);

            quotaParameters.Fields = oldFields;

            // Check that update with correct settings has no errors
            resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, quotaParameters);
            Assert.Equal(HttpStatusCode.NoContent, resUpdate.StatusCode);

            // Check that updated settings has correct values
            res = await Fixture.QuotasService.GetQuotaBalancingParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            quotaParameters = res.Content;

            Assert.Equal(1, quotaParameters.Quotas[0].QuotaId);
            Assert.Equal("quota_1", quotaParameters.Quotas[0].QuotaName);
            Assert.Contains("q1,q2", string.Join(',', quotaParameters.Quotas[0].QuotaFieldIds));
            Assert.True(quotaParameters.Quotas[0].IsEnabled);

            Assert.Equal("q1", quotaParameters.Fields[0].FieldId);
            Assert.Equal("q1", quotaParameters.Fields[0].FieldName);
            Assert.True(quotaParameters.Fields[0].IsEnabled);

            Assert.Equal("q2", quotaParameters.Fields[1].FieldId);
            Assert.Equal("q2", quotaParameters.Fields[1].FieldName);
            Assert.True(quotaParameters.Fields[1].IsEnabled);

            Assert.Equal(600, quotaParameters.PromotionPriority);
            Assert.Equal(20, quotaParameters.PromotionThreshold);

            // Check that reset settings has no errors
            var resDelete = await Fixture.QuotasService.ResetQuotaBalancingParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.NoContent, resDelete.StatusCode);

            // Check that reseted settings has correct and default values
            res = await Fixture.QuotasService.GetQuotaBalancingParameters(context.Surveys["S1"].ProjectId);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            quotaParameters = res.Content;

            Assert.Equal(1, quotaParameters.Quotas[0].QuotaId);
            Assert.Equal("quota_1", quotaParameters.Quotas[0].QuotaName);
            Assert.Contains("q1,q2", string.Join(',', quotaParameters.Quotas[0].QuotaFieldIds));
            Assert.False(quotaParameters.Quotas[0].IsEnabled);

            Assert.Equal("q1", quotaParameters.Fields[0].FieldId);
            Assert.Equal("q1", quotaParameters.Fields[0].FieldName);
            Assert.False(quotaParameters.Fields[0].IsEnabled);

            Assert.Equal("q2", quotaParameters.Fields[1].FieldId);
            Assert.Equal("q2", quotaParameters.Fields[1].FieldName);
            Assert.False(quotaParameters.Fields[1].IsEnabled);

            Assert.Equal(500, quotaParameters.PromotionPriority);
            Assert.Equal(10, quotaParameters.PromotionThreshold);
        }
    }

}