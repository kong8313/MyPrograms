using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class SystemSettingsTests : IntegrationTestBase<SystemSettingsFixture>, IClassFixture<SystemSettingsFixture>
    {
        private Setting[] Settings =
        [
            new Setting()
            {
                Name = "Alerting.SchedulingErrors.IsAlertEnabled",
                Value = "true",
            },
            new Setting()
            {
                Name = "Alerting.SchedulingErrors.NumberOfErrors",
                Value = "5",
            },
            new Setting()
            {
                Name = "Alerting.SchedulingErrors.TimePeriod",
                Value = "5",
            },
            new Setting()
            {
                Name = "Alerting.SchedulingErrors.NotificationFrequency",
                Value = "30",
            }
        ];

        public SystemSettingsTests(ITestOutputHelper outputHelper, SystemSettingsFixture fixture) : base(outputHelper, fixture)
        {
        }

        [Fact(Skip="Test can affect other tests running concurrently")]
        public async Task GetAndSetSystemSetting()
        {
            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var systemSetting = await Fixture.AdminService.GetSetting("Console.CompanyLogoUrl");
                Assert.Equal("\"\"", systemSetting);

                var result = await Fixture.AdminService.SetSetting("Console.CompanyLogoUrl", "http://testurl1");
                Assert.True(result.IsSuccessStatusCode);

                //return previous value
                result = await Fixture.AdminService.SetSetting("Console.CompanyLogoUrl", "");
                Assert.True(result.IsSuccessStatusCode);
            }

            using (Fixture.CreateScopeForCatiAdministrateContext())
            {
                await Fixture.AdminService.GetSetting("Console.CompanyLogoUrl");

                var result = await Fixture.AdminService.SetSetting("Console.CompanyLogoUrl", "http://testurl1");
                Assert.True(result.IsSuccessStatusCode);

                //return previous value
                result = await Fixture.AdminService.SetSetting("Console.CompanyLogoUrl", "");
                Assert.True(result.IsSuccessStatusCode);
            }

            using (Fixture.CreateScope(Fixture.User))
            {
                var result = await Fixture.AdminService.SetSetting("Console.CompanyLogoUrl", "http://testurl1");
                Assert.Equal("Forbidden", result.ReasonPhrase);

                var isAccessDenied = false;
                try
                {
                    await Fixture.AdminService.GetSetting("Console.CompanyLogoUrl");
                }
                catch (Exception ex)
                {
                    Assert.Equal("Response status code does not indicate success: 403 (Forbidden).", ex.Message);
                    isAccessDenied = true;
                }
                Assert.True(isAccessDenied);
            }
        }

        [Fact(Skip="Test can affect other tests running concurrently")]
        public async Task GetAndSetSystemSettings()
        {
            var settingNames = string.Join(",", Settings.Select(x => x.Name));
            using (Fixture.CreateScopeForCatiAdministrateContext())
            {
                // Set settings to initial values
                var result = await Fixture.AdminService.SetSettings(Settings);
                Assert.True(result.IsSuccessStatusCode);

                var initialSettings = (await Fixture.AdminService.GetSettings(settingNames)).Content;
                var newSettings = initialSettings.Select(x => new Setting() { Name = x.Name, Value = x.Value }).ToArray();

                Assert.Equal("Alerting.SchedulingErrors.IsAlertEnabled", initialSettings[0].Name);
                Assert.Equal("true", initialSettings[0].Value);
                newSettings[0].Value = "false";

                Assert.Equal("Alerting.SchedulingErrors.NumberOfErrors", initialSettings[1].Name);
                Assert.Equal("5", initialSettings[1].Value);
                newSettings[1].Value = "3";

                Assert.Equal("Alerting.SchedulingErrors.TimePeriod", initialSettings[2].Name);
                Assert.Equal("00:05:00", initialSettings[2].Value);
                newSettings[2].Value = "10";

                Assert.Equal("Alerting.SchedulingErrors.NotificationFrequency", initialSettings[3].Name);
                Assert.Equal("00:30:00", initialSettings[3].Value);
                newSettings[3].Value = "6";

                result = await Fixture.AdminService.SetSettings(newSettings);
                Assert.True(result.IsSuccessStatusCode);

                var settings = (await Fixture.AdminService.GetSettings(settingNames)).Content;

                Assert.Equal(newSettings[0].Name, settings[0].Name);
                Assert.Equal(newSettings[0].Value, settings[0].Value);

                Assert.Equal(newSettings[1].Name, settings[1].Name);
                Assert.Equal(newSettings[1].Value, settings[1].Value);

                Assert.Equal(newSettings[2].Name, settings[2].Name);
                Assert.Equal("00:10:00", settings[2].Value);

                Assert.Equal(newSettings[3].Name, settings[3].Name);
                Assert.Equal("00:06:00", settings[3].Value);
            }

            using (Fixture.CreateScope(Fixture.User))
            {
                var result = await Fixture.AdminService.SetSettings(Settings);
                Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);

                var result2 = await Fixture.AdminService.GetSettings(settingNames);
                Assert.Equal(HttpStatusCode.Forbidden, result2.StatusCode);
            }
        }

        [Fact]
        public async Task NotPossibleToGetOrSetNoneNotificationSettings()
        {
            var settingNames = "Server.AccessAllowedIPAddresses";
            using (var scope = Fixture.CreateScopeForCatiAdministrateContext())
            {
                var result = await Fixture.AdminService.GetSettings(settingNames);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Empty(result.Content);

                var companyId = Fixture.TestCompanyId;
                var systemSettingsCache = scope.GetService<ISystemSettingsCache>();

                var notAllowedSetting = systemSettingsCache.GetWithNoCache(settingNames, companyId);

                var result2 = await Fixture.AdminService.SetSettings([new Setting() { Name = settingNames, Value = $"{notAllowedSetting} some other value" }
                ]);
                Assert.Equal(HttpStatusCode.OK, result2.StatusCode);

                var notAllowedSettingAfterChange = systemSettingsCache.GetWithNoCache(settingNames, companyId);
                // Check setting was not changed
                Assert.Equal(notAllowedSetting, notAllowedSettingAfterChange);
            }
        }
    }
}
