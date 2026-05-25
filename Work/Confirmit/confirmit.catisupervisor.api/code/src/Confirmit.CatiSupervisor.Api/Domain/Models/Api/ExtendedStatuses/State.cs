using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses
{
    public class State
    {
        public int StateId { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
        public int StateGroupId { get; set; }
        public int DisableActivation { get; set; }
        public bool FcdAction { get; set; }
        public string AaporCode { get; set; }

        public State()
        {
        }

        public State(BvState state)
        {
            StateId = state.StateId;
            Name = state.Name;
            Priority = state.Priority;
            StateGroupId = state.StateGroupId;
            DisableActivation = state.Da;
            FcdAction = state.FcdAction;
            AaporCode = state.AaporCode;
        }
    }
}
