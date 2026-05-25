using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class CallManagementViewsTests : IntegrationTestBase<CallManagementViewsFixture>, IClassFixture<CallManagementViewsFixture>
    {
        public CallManagementViewsTests(ITestOutputHelper outputHelper, CallManagementViewsFixture fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task CallManagementView_Add_Update_DefaultViewChanged()
        {
            var context = await new TestData().CreateAsync(Fixture);

            var viewName1 = $"TestView1_{DateTime.Now.Ticks}";
            var viewName2 = $"TestView2_{DateTime.Now.Ticks}";
            var newView1 = new CallManagementView
            {
                Name = viewName1,
                IsDefault = true,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.InterviewId
                }
            };

            var newView2 = new CallManagementView
            {
                Name = viewName2,
                IsDefault = true,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.InterviewId
                }
            };

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            using (var scope = Fixture.CreateScope(user))
            {
                var addResponse = await Fixture.CallManagementViewsService.Add(newView1);
                Assert.Equal(HttpStatusCode.NoContent, addResponse.StatusCode);
                var getResponse = await Fixture.CallManagementViewsService.Get();
                var defaultView = getResponse.Content.Single(v => v.IsDefault);
                Assert.Equal(viewName1, defaultView.Name);

                addResponse = await Fixture.CallManagementViewsService.Add(newView2);
                Assert.Equal(HttpStatusCode.NoContent, addResponse.StatusCode);
                getResponse = await Fixture.CallManagementViewsService.Get();
                defaultView = getResponse.Content.Single(v => v.IsDefault);
                Assert.Equal(viewName2, defaultView.Name);

                var updateResponse = await Fixture.CallManagementViewsService.Update(newView1.Name, newView1);
                Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
                getResponse = await Fixture.CallManagementViewsService.Get();
                defaultView = getResponse.Content.Single(v => v.IsDefault);
                Assert.Equal(viewName1, defaultView.Name);
            }
        }

        [Fact]
        public async Task CallManagementView_Add_Update_Delete_FullWorkflow()
        {
            var context = await new TestData().CreateAsync(Fixture);

            var viewName = $"TestViewWorkflow_{DateTime.Now.Ticks}";
            var newView = new CallManagementView
            {
                Name = viewName,
                IsDefault = false,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.InterviewId
                }
            };
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            using (var scope = Fixture.CreateScope(user))
            {
                var addResponse = await Fixture.CallManagementViewsService.Add(newView);
                Assert.Equal(HttpStatusCode.NoContent, addResponse.StatusCode);

                var getResponse1 = await Fixture.CallManagementViewsService.Get();
                var addedView = getResponse1.Content.FirstOrDefault(v => v.Name == viewName);
                Assert.NotNull(addedView);
                Assert.Equal(1, addedView.Columns.Count);
                Assert.Equal(CallManagementColumnKey.InterviewId, addedView.Columns[0]);
                Assert.False(addedView.IsDefault);

                var updatedView = new CallManagementView
                {
                    Name = viewName + "_updated",
                    IsDefault = true,
                    Columns = new List<CallManagementColumnKey>
                    {
                        CallManagementColumnKey.TelephoneNumber,
                        CallManagementColumnKey.RespondentName,
                        CallManagementColumnKey.Priority,
                        CallManagementColumnKey.AppointmentTime
                    }
                };

                var updateResponse = await Fixture.CallManagementViewsService.Update(viewName, updatedView);
                Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

                var getResponse2 = await Fixture.CallManagementViewsService.Get();
                var retrievedView = getResponse2.Content.FirstOrDefault(v => v.Name == viewName);
                Assert.Null(retrievedView);
                
                retrievedView = getResponse2.Content.FirstOrDefault(v => v.Name == updatedView.Name);
                Assert.NotNull(retrievedView);
                
                Assert.True(retrievedView.IsDefault);
                Assert.Equal(4, retrievedView.Columns.Count);
                Assert.Equal(CallManagementColumnKey.TelephoneNumber, retrievedView.Columns[0]);
                Assert.Equal(CallManagementColumnKey.RespondentName, retrievedView.Columns[1]);
                Assert.Equal(CallManagementColumnKey.Priority, retrievedView.Columns[2]);
                Assert.Equal(CallManagementColumnKey.AppointmentTime, retrievedView.Columns[3]);

                var deleteResponse = await Fixture.CallManagementViewsService.Delete(viewName);
                Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

                var getResponse3 = await Fixture.CallManagementViewsService.Get();
                var deletedView = getResponse3.Content.FirstOrDefault(v => v.Name == viewName);
                Assert.Null(deletedView);
            }
        }
        
        [Fact]
        public async Task CallManagementView_Add_Update_InvalidRequests_ErrorCodesExpected()
        {
            var context = await new TestData().CreateAsync(Fixture);

            var viewName1 = $"TestView1_{DateTime.Now.Ticks}";
            var viewName2 = $"TestView2_{DateTime.Now.Ticks}";
            var newView1 = new CallManagementView
            {
                Name = viewName1,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.TelephoneNumber
                }
            };
            
            var newView2 = new CallManagementView
            {
                Name = viewName2,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.TelephoneNumber
                }
            };
            
            var emptyView = new CallManagementView
            {
                Name = string.Empty,
                Columns = new List<CallManagementColumnKey>
                {
                    CallManagementColumnKey.TelephoneNumber
                }
            };
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            using (var scope = Fixture.CreateScope(user))
            {
                var addResponse = await Fixture.CallManagementViewsService.Add(newView1);
                Assert.Equal(HttpStatusCode.NoContent, addResponse.StatusCode);
                addResponse = await Fixture.CallManagementViewsService.Add(newView2);
                Assert.Equal(HttpStatusCode.NoContent, addResponse.StatusCode);


                addResponse = await Fixture.CallManagementViewsService.Add(newView1);
                Assert.Equal(HttpStatusCode.BadRequest, addResponse.StatusCode);
                Assert.Equal("\"callManagementViewAlreadyExists\"", addResponse.Error.Content);

                addResponse = await Fixture.CallManagementViewsService.Add(emptyView);
                Assert.Equal(HttpStatusCode.BadRequest, addResponse.StatusCode);
                Assert.Equal("\"callManagementViewNameIsNotValid\"", addResponse.Error.Content);


                var updateResponse = await Fixture.CallManagementViewsService.Update("invalidViewName", newView1);
                Assert.Equal(HttpStatusCode.NotFound, updateResponse.StatusCode);

                updateResponse = await Fixture.CallManagementViewsService.Update(viewName1, newView2);
                Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);
                Assert.Equal("\"callManagementViewAlreadyExists\"", updateResponse.Error.Content);

                updateResponse = await Fixture.CallManagementViewsService.Update(viewName1, emptyView);
                Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);
                Assert.Equal("\"callManagementViewNameIsNotValid\"", updateResponse.Error.Content);
            }
        }
    }
}