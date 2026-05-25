using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class ConfigurationTests : IntegrationTestBase<ConfigurationFixture>, IClassFixture<ConfigurationFixture>
    {
        public ConfigurationTests(ITestOutputHelper outputHelper, ConfigurationFixture fixture) : base(outputHelper,
            fixture)
        {
        }

        [Fact]
        public async Task SetTableDensity()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var service = Fixture.ConfigurationService;

                // Change density to Condensed
                await service.SetTableDensity(TableDensity.Condensed);
                var configuration = await service.Get();
                Assert.Equal(TableDensity.Condensed, configuration.TableDensity);

                // Change density back to Normal
                await service.SetTableDensity(TableDensity.Normal);
                configuration = await service.Get();
                Assert.Equal(TableDensity.Normal, configuration.TableDensity);
            }
        }

        [Fact]
        public async Task ConfigurationReturnsCorrectMenuItemsForNormalUserWhenPiiIsHiddenAndNot()
        {
            using var scope = Fixture.CreateScope(Fixture.User);

            var configuration = await Fixture.ConfigurationService.Get();
            Assert.Contains(configuration.Modules, x => x == "recordings");
            Assert.Contains(configuration.Modules, x => x == "resources_telephoneBlacklist");

            await Fixture.ChangeHidePiiValueForDefaultCallCenter(Fixture.TestCompanyId, true);
            try
            {
                configuration = await Fixture.ConfigurationService.Get();
                Assert.DoesNotContain(configuration.Modules, x => x == "recordings");
                Assert.DoesNotContain(configuration.Modules, x => x == "resources_telephoneBlacklist");
            }
            finally
            {
                await Fixture.ChangeHidePiiValueForDefaultCallCenter(Fixture.TestCompanyId, false);
            }
        }

        [Fact]
        public async Task ConfigurationAlwaysContainsRecordedInterviewsAndTelephoneBlacklistMenuItemsForAdminUser()
        {
            using var scope = Fixture.CreateScope(await Fixture.CreateAdminUserAsync());

            var configuration = await Fixture.ConfigurationService.Get();
            Assert.Contains(configuration.Modules, x => x == "recordings");
            Assert.Contains(configuration.Modules, x => x == "resources_telephoneBlacklist");

            await Fixture.ChangeHidePiiValueForDefaultCallCenter(Fixture.TestCompanyId, true);
            try
            {
                configuration = await Fixture.ConfigurationService.Get();
                Assert.Contains(configuration.Modules, x => x == "recordings");
                Assert.Contains(configuration.Modules, x => x == "resources_telephoneBlacklist");
            }
            finally
            {
                await Fixture.ChangeHidePiiValueForDefaultCallCenter(Fixture.TestCompanyId, false);
            }
        }

        [Fact]
        public async Task ConfigurationContainsCorrectSystemSettingsValues()
        {
            using var scope = Fixture.CreateScope(await Fixture.CreateAdminUserAsync());
            var companyId = Fixture.TestCompanyId;
            var systemSettings = scope.GetService<ISystemSettingsCache>();

            var configuration = await Fixture.ConfigurationService.Get();
            
            Assert.Equal(systemSettings.Get("CallGroup.Enabled", companyId, bool.Parse), configuration.Surveys.CallGroupsEnabled);
            Assert.Equal(systemSettings.Get("Toggle.EnableInbound", companyId, bool.Parse), configuration.Surveys.InboundEnabled);
            Assert.Equal(systemSettings.Get("Toggle.EnableInternalTransfer", companyId, bool.Parse), configuration.Surveys.InternalTransferEnabled);
            Assert.Equal(systemSettings.Get("Toggle.EnableExternalTransfer", companyId, bool.Parse), configuration.Surveys.ExternalTransferEnabled);
            
            Assert.Equal(systemSettings.Get("QuotaClustering.Enabled", companyId, bool.Parse), configuration.IsQuotaClusteringEnabled);
            Assert.Equal(systemSettings.Get("RecordedInterviews.MaxSaved", companyId, int.Parse), configuration.RecordedInterviewsMaxSaved);
            Assert.Equal(systemSettings.Get("Supervisor.SurveysListOldStyleEnabled", companyId, bool.Parse), configuration.SurveysListOldStyleEnabled);
            var dfExpPeriod = TimeSpan.Parse(systemSettings.Get("RoutineMaintenance.Actions.PersonDeferredMonitoringTableCleanup.ExpirationPeriod", companyId)).TotalMilliseconds;
            Assert.Equal(dfExpPeriod, configuration.DeferredMonitoringTableCleanupExpirationPeriod);
            var consoleMessaging = systemSettings.Get("Console.EnableMessageFormToolbarButton", companyId, bool.Parse);
            var consoleTwoWayMessaging = systemSettings.Get("Console.EnableTwoWayMessaging", companyId, bool.Parse);
            Assert.Equal(consoleMessaging & consoleTwoWayMessaging, configuration.IsMessagingEnabled);
            Assert.Equal(systemSettings.Get("Supervisor.ShowClassicStyleButton", companyId, bool.Parse), configuration.ShowClassicStyleButton);
        }

        [Fact]
        public async Task CallHistoryCustomFieldsConfigurationTest()
        {
            using var scope = Fixture.CreateScope(await Fixture.CreateAdminUserAsync());

            var setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields(new CallHistoryCustomField[] { });
            Assert.Equal(HttpStatusCode.NoContent, setFieldsResponse.StatusCode);

            var customFields = await Fixture.ConfigurationService.GetCallHistoryCustomFields();
            Assert.Empty(customFields);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields(null);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields(new CallHistoryCustomField[] { null });
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields(new CallHistoryCustomField[] { new CallHistoryCustomField() { } });
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 0,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respId"
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = -1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respId"
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 6,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respId"
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = ""
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "veryveryveryveryveryveryveryverylonglonglonglonglonglongstring"
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respid",
                    DisplayName = "veryveryveryveryveryveryveryverylonglonglonglonglonglongstring"
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respid",
                    DisplayName = "respid",
                    Description = String.Concat(Enumerable.Repeat("veryveryveryveryveryveryveryverylonglonglonglonglonglongstring", 5))
                }
            ]);
            Assert.Equal(HttpStatusCode.BadRequest, setFieldsResponse.StatusCode);

            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields([
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respId"
                }
            ]);
            Assert.Equal(HttpStatusCode.NoContent, setFieldsResponse.StatusCode);


            var expected = new[] {
                new CallHistoryCustomField() {
                    Id = 1,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "respId",
                    IsActive = true,
                },
                new CallHistoryCustomField() {
                    Id = 2,
                    SourceTable = CallHistoryCustomFieldSourceTable.Respondent,
                    SourceFieldName = "field2",
                    IsActive = false,
                },
                new CallHistoryCustomField() {
                    Id = 3,
                    SourceTable = CallHistoryCustomFieldSourceTable.Response,
                    SourceFieldName = "field3"
                },
                new CallHistoryCustomField() {
                    Id = 4,
                    SourceTable = CallHistoryCustomFieldSourceTable.Response,
                    SourceFieldName = "field4"
                },
                new CallHistoryCustomField() {
                    Id = 5,
                    SourceTable = CallHistoryCustomFieldSourceTable.CallHistoryLoop,
                    SourceFieldName = "field5",
                    DisplayName = "field5Name",
                    Description = "Field5Description"
                }
            };
            setFieldsResponse = await Fixture.ConfigurationService.SetCallHistoryCustomFields(expected);
            Assert.Equal(HttpStatusCode.NoContent, setFieldsResponse.StatusCode);

            var actual = await Fixture.ConfigurationService.GetCallHistoryCustomFields();
            Assert.Equal(5, actual.Count);
            for (int i = 0; i < 5; i++)
            {
                Assert.Equal(expected[i].Id, actual[i].Id);
                Assert.Equal(expected[i].SourceTable, actual[i].SourceTable);
                Assert.Equal(expected[i].SourceFieldName, actual[i].SourceFieldName);
                Assert.Equal(expected[i].DisplayName, actual[i].DisplayName);
                Assert.Equal(expected[i].Description, actual[i].Description);
                Assert.Equal(expected[i].IsActive, actual[i].IsActive);
            }
        }
    }
}