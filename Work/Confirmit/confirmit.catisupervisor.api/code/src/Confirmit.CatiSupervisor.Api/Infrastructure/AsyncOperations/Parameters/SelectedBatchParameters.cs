using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters
{
    public class SelectedBatchParameters : BatchParameters
    {
        public int[] Items { get; set; }

        public SelectedBatchParameters() { }

        public SelectedBatchParameters(IEnumerable<int> items)
        {
            Items = items.ToArray();
        }

        public override BatchType Type => BatchType.Selected;
    }
}