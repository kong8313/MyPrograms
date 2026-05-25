using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly ISurveyQueries _surveyQueries;
        private readonly IConfigurationClient _configurationClient;
        private readonly RefitRetryCaller _refitRetryCaller;
        private readonly ILogger<LanguageService> _logger;

        private readonly IMemoryCache _memoryCache = new MemoryCache(new MemoryCacheOptions());
        private const string CacheKey = "survey_languages";
        private static readonly TimeSpan CacheTimeout = TimeSpan.FromMinutes(5);

        public LanguageService(
            ISurveyQueries surveyQueries,
            RefitRetryCaller refitRetryCaller,
            IConfigurationClient configurationClient, 
            ILogger<LanguageService> logger)
        {
            _surveyQueries = surveyQueries;
            _refitRetryCaller = refitRetryCaller;
            _configurationClient = configurationClient;
            _logger = logger;
        }

        public async Task<List<LanguageInfo>> GetSurveyLanguages(int companyId, string projectId)
        {
            using (new ExecutionTimeLogger())
            {
                var allLanguages = await GetSystemLanguages();

                var (defaultLanguageId, surveyLanguageIds) = await _surveyQueries.GetLanguages(companyId, projectId);

                var result = allLanguages
                    .Where(x => surveyLanguageIds.Contains(x.Id))
                    .Select(x => new LanguageInfo
                    {
                        Id = x.Id,
                        Name = x.Name,
                        IsDefault = x.Id == defaultLanguageId
                    }).ToList();

                return result;
            }
        }

        private async Task<List<SystemLanguage>> GetSystemLanguages()
        {
            return await _memoryCache.GetOrCreateAsync(CacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheTimeout;

                if (_refitRetryCaller == null)
                {
                    _logger.LogError("RefitRetryCaller is Null in GetSystemLanguages");
                }

                if (_configurationClient == null)
                {
                    _logger.LogError("ConfigurationClient is Null in GetSystemLanguages");
                }

                var getSystemLanguagesResponse = await _refitRetryCaller.CallAsync(async () =>
                            await _configurationClient.GetSystemLanguages(),
                        "system-configuration",
                        nameof(_configurationClient.GetSystemLanguages));

                if (getSystemLanguagesResponse?.Content == null)
                {
                    _logger.LogError($"Incorrect getSystemLanguagesResponse. ErrorReasonPhrase: {getSystemLanguagesResponse?.Error?.ReasonPhrase}, ErrorStatusCode: {getSystemLanguagesResponse?.Error?.StatusCode}, ErrorContent: {getSystemLanguagesResponse?.Error?.Content}. StatusCode: {getSystemLanguagesResponse?.StatusCode}, ReasonPhrase: {getSystemLanguagesResponse?.ReasonPhrase}");
                }

                var allLanguages = getSystemLanguagesResponse.Content.Items;

                if (allLanguages == null || allLanguages.Count == 0)
                {
                    entry.Dispose();
                    return new List<SystemLanguage>();
                }

                return allLanguages;
            });
        }
    }
}
