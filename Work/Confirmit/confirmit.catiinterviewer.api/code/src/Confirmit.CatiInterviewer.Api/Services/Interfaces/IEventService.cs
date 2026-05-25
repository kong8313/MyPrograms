using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IEventService
    {
        Task SaveEvents(int companyId, int personId, EventsBatchData batch);
    }
}
