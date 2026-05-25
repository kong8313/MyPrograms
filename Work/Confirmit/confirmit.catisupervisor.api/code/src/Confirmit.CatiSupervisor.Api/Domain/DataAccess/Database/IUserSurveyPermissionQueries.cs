using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public interface IUserSurveyPermissionQueries
    {
        Task WriteUserSurveyPermissionToDb(IEnumerable<string> allowedSurveys);
    }
}