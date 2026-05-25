using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class ExtendedStatusesTests : IntegrationTestBase<ExtendedStatusesImp>, IClassFixture<ExtendedStatusesImp>
    {
        const int DefaultStateGroupId = 27;

        public ExtendedStatusesTests(ExtendedStatusesImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task GetDefaultStatusGroup()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var actualStateGroup = await Fixture.ExtendedStatusesService.GetStatusGroup();

                var expectedStateGroup = CreateDefaultStateGroup();

                AssertStateGroups(expectedStateGroup, actualStateGroup);
            }
        }

        [Fact]
        public async Task GetAllStatusGroups()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var stateGroups = (await Fixture.ExtendedStatusesService.GetStatusGroups()).ToList();

                var dbContext = CatiDatabaseContextFactory.Create(Fixture.TestCompanyId);

                var actualStateGroups = dbContext.BvStateGroup.ToList().Select(x => new StateGroup(x)).ToList();

                Assert.Equal(actualStateGroups.Count, stateGroups.Count);
                for (int i = 0; i < stateGroups.Count; i++)
                {
                    AssertStateGroups(stateGroups[i], actualStateGroups[i]);
                }
            }
        }

        [Fact]
        public async Task GetSpecificStatusGroup()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var actualStateGroup = await Fixture.ExtendedStatusesService.GetStatusGroup(DefaultStateGroupId);

                var expectedStateGroup = CreateDefaultStateGroup();

                AssertStateGroups(expectedStateGroup, actualStateGroup);
            }
        }

        [Fact]
        public async Task GetWrongStatusGroup()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var ex = await Record.ExceptionAsync(() => Fixture.ExtendedStatusesService.GetStatusGroup(10001));

                Assert.NotNull(ex);
                Assert.Equal("Response status code does not indicate success: 404 (Not Found).", ex.Message);
            }
        }

        [Fact]
        public async Task GetDefaultExtendedStatuses()
        {
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys();
            
            using (Fixture.CreateScope(user))
            {
                var temp = await Fixture.ExtendedStatusesService.GetStatusesForDefaultGroup();
                var actualExtendedStates = temp.ToList();

                var expectedStates = CreateFirst30DefaultStates();

                Assert.True(actualExtendedStates.All(x => x.StateGroupId == DefaultStateGroupId));

                AssertStates(expectedStates, actualExtendedStates.Where(x => x.StateId < 31).ToList());
            }
        }

        [Fact]
        public async Task GetExtendedStatusesForSpecificGroup()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var temp = await Fixture.ExtendedStatusesService.GetStatusesByGroupId(DefaultStateGroupId);
                var actualExtendedStates = temp.ToList();

                var expectedStates = CreateFirst30DefaultStates();

                Assert.True(actualExtendedStates.All(x => x.StateGroupId == DefaultStateGroupId));

                AssertStates(expectedStates, actualExtendedStates.Where(x => x.StateId < 31).ToList());
            }
        }

        [Fact]
        public async Task GetSpecificExtendedStatusForDefaultGroup()
        {
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys();
            
            using (Fixture.CreateScope(user))
            {
                var actualExtendedState = await Fixture.ExtendedStatusesService.GetStatusForDefaultGroupByStateId(1);

                var expectedStates = new State() {
                    StateId = 1,
                    Name = "Appointment",
                    StateGroupId = DefaultStateGroupId,
                    Priority = 1000,
                    DisableActivation = 0,
                    FcdAction = true
                };

                AssertState(expectedStates, actualExtendedState);
            }
        }

        [Fact]
        public async Task GetSpecificExtendedStatusForSpecificGroup()
        {
            using (Fixture.CreateScope(Fixture.User))
            {
                var actualExtendedState = await Fixture.ExtendedStatusesService.GetStatusByGroupIdAndStateId(DefaultStateGroupId, 1);

                var expectedStates = new State() {
                    StateId = 1,
                    Name = "Appointment",
                    StateGroupId = DefaultStateGroupId,
                    Priority = 1000,
                    DisableActivation = 0,
                    FcdAction = true
                };

                AssertState(expectedStates, actualExtendedState);
            }
        }

        private void AssertStates(List<State> expectedStates, List<State> actualStates)
        {
            Assert.Equal(expectedStates.Count, actualStates.Count);

            for (int i = 0; i < expectedStates.Count; i++)
            {
                AssertState(expectedStates[i], actualStates[i]);
            }
        }

        private void AssertState(State expectedState, State actualState)
        {
            Assert.Equal(expectedState.StateId, actualState.StateId);
            Assert.Equal(expectedState.Name, actualState.Name);
            Assert.Equal(expectedState.StateGroupId, actualState.StateGroupId);
            Assert.Equal(expectedState.Priority, actualState.Priority);
            Assert.Equal(expectedState.DisableActivation, actualState.DisableActivation);
            Assert.Equal(expectedState.FcdAction, actualState.FcdAction);
            Assert.Equal(expectedState.AaporCode, actualState.AaporCode);
        }

        private void AssertStateGroups(StateGroup expectedStateGroup, StateGroup actualStateGroup)
        {
            Assert.Equal(expectedStateGroup.Id, actualStateGroup.Id);
            Assert.Equal(expectedStateGroup.Name, actualStateGroup.Name);
            Assert.Equal(expectedStateGroup.Order, actualStateGroup.Order);
            Assert.Equal(expectedStateGroup.Deleted, actualStateGroup.Deleted);
        }

        private StateGroup CreateDefaultStateGroup()
        {
            return new StateGroup() {
                Id = 27,
                Name = "Default group",
                Order = 1,
                Deleted = 0
            };
        }

        private List<State> CreateFirst30DefaultStates()
        {
            var states = new List<State> {
                new State() { StateId = 1, Name = "Appointment" },
                new State() { StateId = 2, Name = "Busy", AaporCode = "3.121" },
                new State() { StateId = 3, Name = "No reply", AaporCode = "3.122" },
                new State() { StateId = 4, Name = "Quota failure", AaporCode = "4.8" },
                new State() { StateId = 5, Name = "Refusal", AaporCode = "2.11" },
                new State() { StateId = 6, Name = "Terminated" },
                new State() { StateId = 7, Name = "Answer phone", AaporCode = "3.123" },
                new State() { StateId = 8, Name = "Modem", AaporCode = "4.2" },
                new State() { StateId = 9, Name = "Fax", AaporCode = "4.2" },
                new State() { StateId = 10, Name = "Congestion" },
                new State() { StateId = 11, Name = "Unobtainable", AaporCode = "3.1255" },
                new State() { StateId = 12, Name = "Nuisance" },
                new State() { StateId = 13, Name = "Completed", AaporCode = "1.1" },
                new State() { StateId = 14, Name = "Screened", AaporCode = "4.7" },
                new State() { StateId = 15, Name = "Returned not dialled" },
                new State() { StateId = 16, Name = "Fresh sample", AaporCode = "3.11" },
                new State() { StateId = 17, Name = "Blacklist" },
                new State() { StateId = 18, Name = "Not automatically dialled (ie manual dialling)" },
                new State() { StateId = 19, Name = "Status not sensed" },
                new State() { StateId = 20, Name = "Transfer to Web" },
                new State() { StateId = 21, Name = "Transfer to CATI" },
                new State() { StateId = 22, Name = "Transfer to CAPI" },
                new State() { StateId = 23, Name = "Transfer to IVR" },
                new State() { StateId = 24, Name = "Interrupted by interviewer" },
                new State() { StateId = 25, Name = "Returned dialler expired" },
                new State() { StateId = 26, Name = "Interrupted by system" },
                new State() { StateId = 27, Name = "Filtered by call delivery", AaporCode = "4.8" },
                new State() { StateId = 28, Name = "Stopped" },
                new State() { StateId = 29, Name = "Telephony failure", AaporCode = "3.2155" },
                new State() { StateId = 30, Name = "Error" },
            };

            foreach (var state in states)
            {
                state.StateGroupId = DefaultStateGroupId;
                state.Priority = 1;
                state.DisableActivation = 0;
                state.FcdAction = false;
            }

            states[0].Priority = 1000;
            states[0].FcdAction = true;

            states[12].DisableActivation = 1;
            states[16].DisableActivation = 1;

            return states;
        }
    }
}