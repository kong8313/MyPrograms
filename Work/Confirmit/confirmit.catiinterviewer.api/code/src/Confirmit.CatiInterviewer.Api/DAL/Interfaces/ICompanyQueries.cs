using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ICompanyQueries
    {
        Task<Company> TryGetByAliasAsync(string alias);
        Task<Company> TryGetByIdAsync(int id);
    }
}
