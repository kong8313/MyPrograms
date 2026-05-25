using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL;

public class IvrSettingsQueries : IIvrSettingsQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public IvrSettingsQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<List<IvrSettings>> GetAll(int companyId)
    {
        var query = @"Select LanguageId, LanguageDescription, WrongInputAudioUrl, WrongInputText, WrongInputExitAudioUrl, WrongInputExitText 
                    FROM BvIvrSettings";

        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            return (await connection.QueryAsync<IvrSettings>(query)).ToList();
        }
    }
}