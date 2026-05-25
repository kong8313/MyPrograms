using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Dapper;

namespace Confirmit.Cati.Agent.xIntegrationTests.QuotaBalancing;

public class QuotaBalancingTools
{
    public const float DefaultPromotionCoefficient = (float)1.0;

    private readonly StubSystemSettingsCache _stubSystemSettingsCache;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly IUserInfo _userInfo;
    private readonly QuotaBalancingService _quotaBalancingService;

    public QuotaBalancingTools(
        StubSystemSettingsCache stubSystemSettingsCache, 
        ISqlConnectionProvider sqlConnectionProvider, 
        IUserInfo userInfo, 
        QuotaBalancingService quotaBalancingService)
    {
        _stubSystemSettingsCache = stubSystemSettingsCache;
        _sqlConnectionProvider = sqlConnectionProvider;
        _userInfo = userInfo;
        _quotaBalancingService = quotaBalancingService;
    }

    public void SetProcessedCallsPerMinute(int processedCallsPerMinute, int completedCallsPerMinute, int surveyId)
    {
        var query = "UPDATE [BvAggregateSurveyAlertStatus] SET [CountCalls] = @CountCalls, [StrikeRate] = @StrikeRate WHERE [SID] = @surveyId";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        connection.Query(query, new { CountCalls = processedCallsPerMinute * 60, StrikeRate = completedCallsPerMinute * 60, surveyId });
    }

    public void SetSleepPeriod(int sleepPeriodInMinutes)
    {
        _stubSystemSettingsCache.QuotaBalancingMinDelay = TimeSpan.FromMinutes(sleepPeriodInMinutes);
    }

    public void SetMaxViewedCells(int maxViewedCells)
    {
        _stubSystemSettingsCache.QuotaBalancingMaxCellsCount = maxViewedCells;
    }

    public void MarkQuotaAsBalanced(SurveyRef survey, int quotaId, int promotionPriority, string[] filterField, int promotionThreshold)
    {
        var configuration = GetQuotaBalancingConfiguration(survey);
        foreach (var configurationQuota in configuration.Quotas)
        {
            configurationQuota.IsEnabled = configurationQuota.QuotaId == quotaId;
        }

        foreach (var configurationField in configuration.Fields)
        {
            configurationField.IsEnabled = false;
            foreach (var field in filterField)
            {
                if (configurationField.FieldName.Equals(field, StringComparison.OrdinalIgnoreCase))
                {
                    configurationField.IsEnabled = true;
                    break;
                }
            }
        }

        configuration.PromotionPriority = promotionPriority;
        configuration.PromotionThreshold = promotionThreshold;

        SetQuotaBalancingConfiguration(survey, configuration);
    }


    private QuotaBalancingConfiguration GetQuotaBalancingConfiguration(SurveyRef survey)
    {
        var quotas = GetQuotaInfos(survey);
        var fields = quotas.SelectMany(quota => quota.Fields).Distinct().ToArray();
        var balancedQuotas = GetBalancedQuotasForSurvey(survey);
        var balancedFieldIds = GetBalancedFieldsForSurvey(survey).Select(f => f.ToLower()).ToArray();
        var firstQuota = balancedQuotas.FirstOrDefault();

        return new QuotaBalancingConfiguration
        {
            Quotas = quotas.Select(quota => new QuotaBalancingConfiguration.Quota
            {
                QuotaId = quota.QuotaId,
                QuotaName = quota.QuotaName,
                QuotaFieldIds = quota.Fields.Select(x => x.ToLower()).ToArray(),
                IsEnabled = balancedQuotas.Any(x => x.QuotaId == quota.QuotaId)
            }).ToArray(),
            Fields = fields.Select(fieldName => new QuotaBalancingConfiguration.Field
            {
                FieldId = fieldName.ToLower(),
                FieldName = fieldName,
                IsEnabled = balancedFieldIds.Contains(fieldName.ToLower())
            }).ToArray(),
            PromotionPriority = firstQuota?.Priority ?? 500,
            PromotionThreshold = firstQuota?.PromotionThreshold ?? 10,
            //PromotionCoefficient = balancedQuotas.Select(x => x.promotionCoefficient).FirstOrDefault(),
        };
    }

    private QuotaInfo[] GetQuotaInfos(SurveyRef survey)
    {
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);
        using var connection = surveyConnectionInfo.Connection;

        var query = $"SELECT [quotaid], [quotaname] FROM [{surveyConnectionInfo.SchemaName}].[quotas] WHERE [iscati] > 0";
        var quotas =  connection.Query<QuotaInfo>(query).ToArray();

        query = $"SELECT [fieldname] FROM [{surveyConnectionInfo.SchemaName}].[quota_field] WHERE [quotaid] = @QuotaId";
        foreach (var quota in quotas)
        {
            quota.Fields = connection.Query<string>(query, new { quota.QuotaId }).ToArray();
        }

        return quotas;
    }

    private List<BvQuotaBalancingEntity> GetBalancedQuotasForSurvey(SurveyRef survey)
    {
        var query = @"SELECT * FROM [BvQuotaBalancing] WHERE [SurveyId] = @surveyId";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        return connection.Query<BvQuotaBalancingEntity>(query, new { surveyId = survey.SurveyId }).ToList();
    }

    private string[] GetBalancedFieldsForSurvey(SurveyRef survey)
    {
        var query = @"SELECT [FieldName] FROM [BvQuotaFilter] WHERE [SurveyId] = @surveyId";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        return connection.Query<string>(query, new { surveyId = survey.SurveyId }).ToArray();
    }

    private void SetQuotaBalancingConfiguration(SurveyRef survey, QuotaBalancingConfiguration configuration)
    {
        var quotas = configuration.Quotas.Where(x => x.IsEnabled).Select(q => new BvQuotaBalancingEntity
        {
            SurveyId = survey.SurveyId,
            QuotaId = q.QuotaId,
            QuotaName = q.QuotaName,
            Priority = configuration.PromotionPriority,
            PromotionCoefficient = DefaultPromotionCoefficient,
            PromotionThreshold = configuration.PromotionThreshold
        });

        var selectedFields = configuration.Fields.Where(f => f.IsEnabled).ToArray();

        SetBalancedQuotasForSurvey(survey, quotas, selectedFields.Select(x => x.FieldName));
    }

    private void SetBalancedQuotasForSurvey(SurveyRef survey, IEnumerable<BvQuotaBalancingEntity> quotas, IEnumerable<string> fields)
    {
        var query = @"
DELETE FROM [BvQuotaBalancing] WHERE [SurveyId] = @surveyId
DELETE FROM [BvQuotaFilter] WHERE [SurveyId] = @surveyId";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        connection.Query(query, new { surveyId = survey.SurveyId });

        string insertSql =
            "INSERT dbo.[BvQuotaBalancing] ([surveyId],[quotaId],[quotaName],[priority],[promotionThreshold],[promotionCoefficient])\r\n" +
            "VALUES (@surveyId,@quotaId,@quotaName,@priority,@promotionThreshold, @promotionCoefficient)";

        foreach (var quota in quotas ?? new BvQuotaBalancingEntity[] { })
        {
            connection.Query(insertSql, new 
            { 
                surveyId = quota.SurveyId, 
                quotaId = quota.QuotaId,
                quotaName = quota.QuotaName,
                priority = quota.Priority,
                promotionThreshold = quota.PromotionThreshold,
                promotionCoefficient = quota.PromotionCoefficient
            });
        }

        insertSql = "INSERT dbo.[BvQuotaFilter] ([surveyId], [FieldName]) VALUES (@surveyId, @FieldName)";
        foreach (var field in fields ?? new string[] { })
        {
            connection.Query(insertSql, new { surveyId = survey.SurveyId, FieldName = field });
        }
    }

    public async Task<int> BalanceQuotaIfNeeded(SurveyRef survey, QuotaData quota, int periodInMinutes, int promotionPriority, int promotionThreshold)
    {
        var quotas = new List<BvQuotaBalancingEntity>
        {
            new()
            {
                QuotaId = quota.Id,
                QuotaName = quota.Name,
                SurveyId = survey.SurveyId,
                Priority = promotionPriority,
                PromotionCoefficient = 0.8f,
                PromotionThreshold = promotionThreshold
            }
        };

        var res = await _quotaBalancingService.BalanceQuotaIfNeeded(
            _userInfo.CompanyId, survey.SurveyId, survey.ProjectId, TimeSpan.FromMinutes(periodInMinutes), quotas);

        return res.TotalPromotedCalls;
    }

    public int[] GetInterviewIdByPromotion(int surveyId, int promotionPriority)
    {
        var query = "SELECT [InterviewID] FROM [BvSvySchedule] WHERE [SurveySID] = @surveyId AND [Priority] = @promotionPriority AND [CallState] > 0 ORDER BY [InterviewID]";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        return connection.Query<int>(query, new { surveyId, promotionPriority }).ToArray();
    }

    public List<BvPromotionHistoryEntity> GetOrderedPromotionHistory(int surveyId, string quotaName, DateTime startTime)
    {
        var query = "SELECT * FROM [dbo].[BvPromotionHistory] WHERE SurveyId=@surveyId AND quotaName=@quotaName AND FiredTime >= @startTime ORDER BY CellId";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        return connection.Query<BvPromotionHistoryEntity>(query, new { surveyId, quotaName, startTime }).ToList();
    }

    public int GetOldPriority(int surveyId, int interviewId)
    {
        var query = "SELECT [OldPriority] FROM [BvSvySchedule] WHERE [SurveySID] = @surveyId AND [InterviewID] = @interviewId AND [CallState] > 0";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(_userInfo.CompanyId);

        return connection.QuerySingle<int>(query, new { surveyId, interviewId });
    }

    private class QuotaBalancingConfiguration
    {
        public class Quota
        {
            public int QuotaId { get; set; }
            public string QuotaName { get; set; }
            public bool IsEnabled { get; set; }
            public string[] QuotaFieldIds { get; set; }
        }

        public class Field
        {
            public string FieldId { get; set; }
            public string FieldName { get; set; }
            public bool IsEnabled { get; set; }
        }

        public Quota[] Quotas { get; set; }
        public Field[] Fields { get; set; }

        public int PromotionPriority { get; set; }
        public int PromotionThreshold { get; set; }
    }

    private class QuotaInfo
    {
        public int QuotaId { get; set; }
        public string QuotaName { get; set; }
        public string[] Fields { get; set; }
    }
}