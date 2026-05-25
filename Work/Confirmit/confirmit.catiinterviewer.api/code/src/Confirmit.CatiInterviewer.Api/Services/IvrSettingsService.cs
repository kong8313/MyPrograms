using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.CatiInterviewer.Api.Services;

public class IvrSettingsService : IIvrSettingsService
{
    private IIvrSettingsQueries _ivrSettingsQueries;
    private readonly IMemoryCache _settingsCache;

    public IvrSettingsService(IIvrSettingsQueries ivrSettingsQueries, IMemoryCache settingsCache)
    {
        _ivrSettingsQueries = ivrSettingsQueries;
        _settingsCache = settingsCache;
    }
    public Task<List<IvrSettings>> GetAll(int companyId)
    {
        return _settingsCache.GetOrCreate($"IvrSettingsService.{companyId}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
            return await _ivrSettingsQueries.GetAll(companyId);
        });
    }
}