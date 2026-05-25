using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryBreakTypeQueries : IBreakTypeQueries
    {
        private readonly List<BreakType> _breakTypes = new List<BreakType>();

        public MemoryBreakTypeQueries(TestContext context)
        {
            _breakTypes = context.BreakTypes.Values.Select(ConvertToBreakType).ToList();
        }

        public Task<IEnumerable<BreakType>> GetAllAsync(int companyId)
        {
            return Task.FromResult(_breakTypes as IEnumerable<BreakType>);
        }

        public Task<BreakType> GetAsync(int companyId, int breakTypeId)
        {
            return Task.FromResult(_breakTypes.FirstOrDefault(x => x.Id == breakTypeId));
        }

        private BreakType ConvertToBreakType(BreakTypeRef breakTypeRef)
        {
            return new BreakType()
            {
                Id = breakTypeRef.Id,
                Name = breakTypeRef.Data.Name,
                Description = breakTypeRef.Data.Description,
                IsPaid = breakTypeRef.Data.IsPaid,
                YellowThreshold = breakTypeRef.Data.YellowThreshold,
                RedThreshold = breakTypeRef.Data.RedThreshold
            };
        }
    }
}
