using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class MemoryIvrSettingsQueries : IIvrSettingsQueries
{
    public Task<List<IvrSettings>> GetAll(int companyId)
    {
        return Task.FromResult(new List<IvrSettings>());
    }
}