using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Newtonsoft.Json;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class InterviewerProductivityReportTemplateTests : IntegrationTestBase<InterviewerProductivityReportTemplateFixture>, IClassFixture<InterviewerProductivityReportTemplateFixture>
    {
        public InterviewerProductivityReportTemplateTests(InterviewerProductivityReportTemplateFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        private InterviewerProductivityReportTemplate _updateForTestTemplate =
            new InterviewerProductivityReportTemplate
            {
                Name = "updated test" + DateTime.UtcNow,
                AccessType = (int)InterviewerProductivityReportAccessTypes.Personal,
                IsPortrait = false,
                IsDefault = false,
                IncludeZeroValues = false,
                ShowDialerAttempts = false,
                IncludeBreakTimeInCalculations = true,
                SplitBySurvey = true,
                TimeRepresentationType = TimeRepresentationType.DateTimeString,
                Columns =
                [
                    new ProductivityReportTemplateColumn()
                    {
                        DisplayName = "FirstColumnUpdated",
                        StandardColumnName = "FirstStandardColumnNameUpdated"
                    },

                    new ProductivityReportTemplateColumnWithStatuses()
                    {
                        DisplayName = "SecondColumnUpdated",
                        StandardColumnName = "SecondStandardColumnNameUpdated",
                        ExtendedStatuses = [1, 2, 3, 4, 5],
                        Visible = false
                    }
                ]
            };

        [Fact]
        public async Task GetTemplatesList()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var templatesList = await Fixture.InterviewerProductivityReportTemplateService.GetList();

                var random = new Random();

                await Fixture.InterviewerProductivityReportTemplateService.Create(
                    GetTestTemplate("gettemplateslist_1" + random.Next()));

                var newTemplatesList = await Fixture.InterviewerProductivityReportTemplateService.GetList();

                Assert.Equal(templatesList.Count() + 1, newTemplatesList.Count());

                await Fixture.InterviewerProductivityReportTemplateService.Create(GetTestTemplate(
                    "gettemplateslist_2" + random.Next(), (int)InterviewerProductivityReportAccessTypes.Personal));

                var updatedTemplatesList = await Fixture.InterviewerProductivityReportTemplateService.GetList();

                Assert.Equal(updatedTemplatesList.Count(), newTemplatesList.Count() + 1);
            }

            var somePersonalTemplate = await FillSomePersonalTemplateId();

            using (Fixture.CreateScope(await Fixture.CreateAdminUserAsync()))
            {
                var templatesListForAdmin = await Fixture.InterviewerProductivityReportTemplateService.GetList();
                Assert.Contains(templatesListForAdmin, x => x.Id == somePersonalTemplate);
            }
        }

        [Fact]
        public async Task GetAndCreateTemplate()
        {
            var random = new Random();
            var somePersonalTemplateId = await FillSomePersonalTemplateId();

            using (Fixture.CreateScope(Fixture.User))
            {
                //create and get template
                var createdTemplate = await CreateNewTemplate("getcreate_1" + random.Next());
                var template = await Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate.Id);

                AssertTemplates(template, createdTemplate);

                //Check not found and forbidden cases
                await AssertResponse.NotFound(Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate.Id + 1));

                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.Get(somePersonalTemplateId));
            }
        }

        [Fact]
        public async Task TryToCreateTwoTemplatesWithSameName()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var name = "conflict" + DateTime.Now.Ticks;
                await CreateNewTemplate(name);

                var response = Fixture.InterviewerProductivityReportTemplateService.Create(GetTestTemplate(name, (int)InterviewerProductivityReportAccessTypes.Public, false));

                await AssertResponse.BadRequest(response);
            }
        }

        [Fact]
        public async Task UpdateTemplate()
        {
            var random = new Random();
            var somePersonalTemplateId = await FillSomePersonalTemplateId();

            using (Fixture.CreateScope(Fixture.User))
            {
                //create and update public template
                var createdTemplate1 = await CreateNewTemplate("updatetemplate_1" + random.Next());
                var updateForCreatedTemplate = GetUpdateForTestTemplate(createdTemplate1.Id);
                await Fixture.InterviewerProductivityReportTemplateService.Update(createdTemplate1.Id, updateForCreatedTemplate);
                var templateAfterUpdate = await Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate1.Id);
                AssertUpdatedTemplate(templateAfterUpdate, createdTemplate1, updateForCreatedTemplate.Name);

                //check not found and forbidden cases
                var updateForTemplate1 = GetUpdateForTestTemplate(createdTemplate1.Id + 1);
                await AssertResponse.NotFound(Fixture.InterviewerProductivityReportTemplateService.Update(createdTemplate1.Id + 1, updateForTemplate1));

                var updateForTemplate2 = GetUpdateForTestTemplate(somePersonalTemplateId);
                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.Update(somePersonalTemplateId, updateForTemplate2));
                await AssertResponse.BadRequest(
                    Fixture.InterviewerProductivityReportTemplateService.Update(somePersonalTemplateId - 1, updateForTemplate2));

                //create and try to update read only template
                var createdTemplate2 = await CreateNewTemplate("updatetemplate_2" + random.Next(), (int)InterviewerProductivityReportAccessTypes.ReadOnly);
                var updateForTestTemplate3 = GetUpdateForTestTemplate(createdTemplate2.Id);
                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.Update(createdTemplate2.Id, updateForTestTemplate3));

                //try to update access type for default template
                var createdTemplate3 = await CreateNewTemplate("updatetemplate_3" + random.Next());
                await Fixture.InterviewerProductivityReportTemplateService.SetAsDefault(createdTemplate3.Id);
                var updateForTestTemplate4 = GetUpdateForTestTemplate(createdTemplate3.Id);
                await Fixture.InterviewerProductivityReportTemplateService.Update(createdTemplate3.Id, updateForTestTemplate4);
                var templateAfterUpdate2 = await Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate3.Id);
                Assert.Equal((int)InterviewerProductivityReportAccessTypes.Public, templateAfterUpdate2.AccessType);
            }
        }

        [Fact]
        public async Task TryToCreateTwoTemplatesWithDifferentNamesAndUpdateSecondTemplateNameLikeFirstOne()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var name = "conflict" + DateTime.Now.Ticks;
                var firstTemplate = await CreateNewTemplate(name);

                var secondTemplate = await CreateNewTemplate(name + "_second");
                secondTemplate.Name = firstTemplate.Name;
                var response = Fixture.InterviewerProductivityReportTemplateService.Update(secondTemplate.Id, secondTemplate);

                await AssertResponse.BadRequest(response);
            }
        }

        [Fact]
        public async Task DeleteTemplate()
        {
            var random = new Random();
            var somePersonalTemplateId = await FillSomePersonalTemplateId();

            using (Fixture.CreateScope(Fixture.User))
            {
                //create and try to delete read only template
                var createdTemplate = await CreateNewTemplate("deletetemplate_1" + random.Next(), (int)InterviewerProductivityReportAccessTypes.ReadOnly);
                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.Delete(createdTemplate.Id));

                //create and delete public template
                var createdTemplate2 = await CreateNewTemplate("deletetemplate_2" + random.Next());
                await AssertResponse.Assert(Fixture.InterviewerProductivityReportTemplateService.Delete(createdTemplate2.Id), HttpStatusCode.NoContent);
                await AssertResponse.NotFound(Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate2.Id));

                //try to delete unexistent template
                await AssertResponse.NotFound(Fixture.InterviewerProductivityReportTemplateService.Delete(createdTemplate2.Id + 1));

                //try to delete personal template from another user
                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.Delete(somePersonalTemplateId));
            }
        }

        [Fact]
        public async Task SetTemplateAsDefault()
        {
            var somePersonalTemplateId = await FillSomePersonalTemplateId();

            using (Fixture.CreateScope(Fixture.User))
            {
                //create new template
                var random = new Random();

                var createdTemplate = await CreateNewTemplate("setasdefault_1" + random.Next());

                //Set as default created template
                await Fixture.InterviewerProductivityReportTemplateService.SetAsDefault(createdTemplate.Id);

                var updatedTemplate = await Fixture.InterviewerProductivityReportTemplateService.Get(createdTemplate.Id);

                Assert.True(updatedTemplate.IsDefault);

                await AssertResponse.Assert(Fixture.InterviewerProductivityReportTemplateService.SetAsDefault(createdTemplate.Id),
                    HttpStatusCode.NoContent);

                await AssertResponse.NotFound(Fixture.InterviewerProductivityReportTemplateService.SetAsDefault(createdTemplate.Id + 1));

                await AssertResponse.Forbidden(Fixture.InterviewerProductivityReportTemplateService.SetAsDefault(somePersonalTemplateId));
            }
        }

        private void AssertUpdatedTemplate(InterviewerProductivityReportTemplate newTemplate,
                InterviewerProductivityReportTemplate oldTemplate, string newName)
        {
            Assert.Equal(oldTemplate.Id, newTemplate.Id);
            Assert.Equal(newName, newTemplate.Name);
            Assert.Equal(oldTemplate.DateCreated.ToString("dd:mm:yyyy hh:mm:ss"),
                newTemplate.DateCreated.ToString("dd:mm:yyyy hh:mm:ss"));
            Assert.Equal(oldTemplate.CreatorName, newTemplate.CreatorName);
            Assert.Equal(oldTemplate.CreatorLogin, newTemplate.CreatorLogin);
            Assert.Equal(_updateForTestTemplate.AccessType, newTemplate.AccessType);
            Assert.NotEqual(oldTemplate.LastModified,
                newTemplate.LastModified);
            Assert.Equal(_updateForTestTemplate.IsPortrait, newTemplate.IsPortrait);
            Assert.Equal(oldTemplate.IsDefault, newTemplate.IsDefault);
            Assert.Equal(_updateForTestTemplate.IncludeZeroValues, newTemplate.IncludeZeroValues);
            Assert.Equal(_updateForTestTemplate.ShowDialerAttempts, newTemplate.ShowDialerAttempts);
            Assert.Equal(_updateForTestTemplate.IncludeBreakTimeInCalculations,
                newTemplate.IncludeBreakTimeInCalculations);
            Assert.Equal(_updateForTestTemplate.SplitBySurvey, newTemplate.SplitBySurvey);
            Assert.Equal(_updateForTestTemplate.TimeRepresentationType, newTemplate.TimeRepresentationType);

            Assert.Equal(JsonConvert.SerializeObject(_updateForTestTemplate.Columns),
                JsonConvert.SerializeObject(newTemplate.Columns));
        }

        private void AssertTemplates(InterviewerProductivityReportTemplate checkedTemplate,
            InterviewerProductivityReportTemplate originalTemplate)
        {
            Assert.Equal(originalTemplate.Id, checkedTemplate.Id);
            Assert.Equal(originalTemplate.Name, checkedTemplate.Name);
            Assert.InRange(checkedTemplate.DateCreated, originalTemplate.DateCreated.AddSeconds(-1),
                originalTemplate.DateCreated.AddSeconds(1));
            Assert.Equal(originalTemplate.CreatorName, checkedTemplate.CreatorName);
            Assert.Equal(originalTemplate.CreatorLogin, checkedTemplate.CreatorLogin);
            Assert.Equal(originalTemplate.AccessType, checkedTemplate.AccessType);
            Assert.InRange(checkedTemplate.LastModified, originalTemplate.LastModified.AddSeconds(-1),
                originalTemplate.LastModified.AddSeconds(1));
            Assert.Equal(originalTemplate.IsPortrait, checkedTemplate.IsPortrait);
            Assert.Equal(originalTemplate.IsDefault, checkedTemplate.IsDefault);
            Assert.Equal(originalTemplate.IncludeZeroValues, checkedTemplate.IncludeZeroValues);
            Assert.Equal(originalTemplate.ShowDialerAttempts, checkedTemplate.ShowDialerAttempts);
            Assert.Equal(originalTemplate.IncludeBreakTimeInCalculations,
                checkedTemplate.IncludeBreakTimeInCalculations);
            Assert.Equal(originalTemplate.SplitBySurvey, checkedTemplate.SplitBySurvey);
            Assert.Equal(originalTemplate.TimeRepresentationType, checkedTemplate.TimeRepresentationType);
            
            Assert.Equal(JsonConvert.SerializeObject(originalTemplate.Columns),
                JsonConvert.SerializeObject(checkedTemplate.Columns));
        }

        private InterviewerProductivityReportTemplate GetTestTemplate(string random, int accessType = (int)InterviewerProductivityReportAccessTypes.Public, bool isDefault = false)
        {
            return new InterviewerProductivityReportTemplate()
            {
                Name = "Test template " + random,
                AccessType = (byte)accessType,
                IsPortrait = true,
                IsDefault = false,
                IncludeZeroValues = true,
                ShowDialerAttempts = true,
                IncludeBreakTimeInCalculations = false,
                SplitBySurvey = false,
                Columns =
                [
                    new ProductivityReportTemplateColumn()
                    {
                        DisplayName = "FirstColumn",
                        StandardColumnName = "FirstStandardColumnName"
                    },

                    new ProductivityReportTemplateColumnWithStatuses()
                    {
                        DisplayName = "SecondColumn",
                        StandardColumnName = "SecondStandardColumnName",
                        ExtendedStatuses = [1, 2, 3],
                        Visible = true
                    }
                ],
                TimeRepresentationType = TimeRepresentationType.Decimal
            };
        }

        private InterviewerProductivityReportTemplate GetUpdateForTestTemplate(int id)
        {
            var random = new Random();
            return new InterviewerProductivityReportTemplate
            {
                Id = id,
                Name = "updated test template" + random.Next(),
                AccessType = (int)InterviewerProductivityReportAccessTypes.Personal,
                IsPortrait = false,
                IsDefault = false,
                IncludeZeroValues = false,
                ShowDialerAttempts = false,
                IncludeBreakTimeInCalculations = true,
                SplitBySurvey = true,
                Columns =
                [
                    new ProductivityReportTemplateColumn()
                    {
                        DisplayName = "FirstColumnUpdated",
                        StandardColumnName = "FirstStandardColumnNameUpdated"
                    },

                    new ProductivityReportTemplateColumnWithStatuses()
                    {
                        DisplayName = "SecondColumnUpdated",
                        StandardColumnName = "SecondStandardColumnNameUpdated",
                        ExtendedStatuses = [1, 2, 3, 4, 5],
                        Visible = false
                    }
                ],
                TimeRepresentationType = TimeRepresentationType.DateTimeString
            };
        }

        private async Task<int> FillSomePersonalTemplateId()
        {
            var random = new Random();
            using (Fixture.CreateScope(await Fixture.CreateUserContextAsync()))
            {
                var createdTemplate = await CreateNewTemplate("somepersonaltemplateid" + random.Next(), (int)InterviewerProductivityReportAccessTypes.Personal);
                return createdTemplate.Id;
            }
        }

        private async Task<InterviewerProductivityReportTemplate> CreateNewTemplate(string name, int accessType = (int)InterviewerProductivityReportAccessTypes.Public, bool isDefault = false)
        {
            var httpResponse = await Fixture.InterviewerProductivityReportTemplateService.Create(GetTestTemplate(name, accessType, isDefault));
            var responseContent = await httpResponse.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<InterviewerProductivityReportTemplate>(responseContent, new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.Auto });
        }
    }
}