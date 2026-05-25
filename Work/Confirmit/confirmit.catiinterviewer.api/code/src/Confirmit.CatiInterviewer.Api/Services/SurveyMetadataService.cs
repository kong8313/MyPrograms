using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.CatiInterviewer.Api.Services;

public class SurveyMetadataService
{
    private readonly MemoryCache _cache;
    private readonly IRespondentQueries _respondentQueries;
    private readonly TimeSpan _expirationTime = TimeSpan.FromMinutes(1);

    public SurveyMetadataService(IRespondentQueries respondentQueries)
    {
        _respondentQueries = respondentQueries;
        _cache = new MemoryCache(new MemoryCacheOptions());
    }

    public async Task<ImmutableHashSet<string>> GetRespondentColumnNames(string projectId)
    {
        var result = await _cache.GetOrCreateAsync(projectId, async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = _expirationTime;

            var columns = await _respondentQueries.GetRespondentTableColumns((string)entry.Key);
            return columns.ToImmutableHashSet();
        });

        return result;
    }
}