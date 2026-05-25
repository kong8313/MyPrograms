using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface IBreakTypesService
    {
        Task<List<BvBreakType>> GetAllBreakTypesAsync();
        Task<BvBreakType> AddBreakTypeAsync(BvBreakType breakType);
    }
}
