using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryCompanyQueries : ICompanyQueries
    {
        private readonly TestContext _context;

        public MemoryCompanyQueries(TestContext context)
        {
            _context = context;
        }

        public Task<Company> TryGetByAliasAsync(string alias)
        {
            Company company = _context.Company.Data.Alias == alias
                ? new Company()
                {
                    Name = _context.Company.Data.Name,
                    Alias = _context.Company.Data.Alias,
                    Id = _context.Company.Id
                }
                : null;

            return Task.FromResult(company);
        }

        public Task<Company> TryGetByIdAsync(int id)
        {
            Company company = _context.Company.Id == id
                ? new Company()
                {
                    Name = _context.Company.Data.Name,
                    Alias = _context.Company.Data.Alias,
                    Id = _context.Company.Id
                }
                : null;

            return Task.FromResult(company);
        }
    }
}