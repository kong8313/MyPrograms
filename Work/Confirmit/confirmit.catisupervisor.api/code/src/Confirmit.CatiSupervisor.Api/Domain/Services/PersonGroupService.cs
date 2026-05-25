using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class PersonGroupService
{
    private readonly PersonGroupQueries _personGroupQueries;
    private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;

    public PersonGroupService(
        PersonGroupQueries personGroupQueries,
        SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher)
    {
        _personGroupQueries = personGroupQueries;
        _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
    }

    public async Task<int> CreatePersonGroup(int companyId, PersonGroup group)
    {
        var insertedId = await _personGroupQueries.CreatePersonGroup(companyId, group);
        _sqlTableUpdatedMessagePublisher.PublishBvPersonGroupUpdated(companyId);

        return insertedId;
    }

    public IQueryable<PersonGroupInfo> GetPersonGroupsIQueryable()
    {
        return _personGroupQueries.GetPersonGroupsIQueryable();
    }

    public async Task<IEnumerable<PersonGroupInfo>> GetAll()
    {
        var queryResult = _personGroupQueries.GetPersonGroupsIQueryable();

        return await queryResult.ToListAsync();
    }

    public async Task UpdatePersonGroup(int companyId, int groupId, PersonGroup group)
    {
        await _personGroupQueries.UpdatePersonGroup(companyId, groupId, group);
        _sqlTableUpdatedMessagePublisher.PublishBvPersonGroupUpdated(companyId);
    }
}