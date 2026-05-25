using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Controllers;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class BreakTypesService : IBreakTypesService
    {
        private readonly BreakTypesQueries _breakTypeQueries;

        public BreakTypesService(BreakTypesQueries breakTypeQueries)
        {
            _breakTypeQueries = breakTypeQueries;
        }

        public async Task<List<BvBreakType>> GetAllBreakTypesAsync()
        {
            var data = await _breakTypeQueries.GetAllBreakTypesAsync();
            return data.ToList();
        }

        public Task<BvBreakType> AddBreakTypeAsync(BvBreakType breakType)
        {
            return _breakTypeQueries.AddAsync(breakType);
        }
    }
}
