using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

public interface IIvrSettingsService
{
    Task<List<IvrSettings>> GetAll(int companyId);
}