using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Models;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Logging;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Domain.Services;

public class QuotaBalancingService : IQuotaBalancingService
{
    private readonly SurveyQueries _surveyQueries;
    private readonly AggregatedSurveyQueries _aggregatedSurveyQueries;
    private readonly PromotionHistoryQueries _promotionHistoryQueries;
    private readonly GetMaxAndMinFilledCellsQueries _getMaxAndMinFilledCellsQueries;
    private readonly SurveyQuotaCellQueries _surveyQuotaCellQueries;
    private readonly QuotaBalancingQueries _quotaBalancingQueries;
    private readonly ILogger<QuotaBalancingService> _logger;
    private readonly QuotaBalancingSettingsProvider _quotaBalancingSettingsProvider;
    private readonly ContextInfoQueries _contextInfoQueries;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly ActivityLogService _activityLogService;

    public QuotaBalancingService(
        SurveyQueries surveyQueries,
        AggregatedSurveyQueries aggregatedSurveyQueries,
        PromotionHistoryQueries promotionHistoryQueries,
        GetMaxAndMinFilledCellsQueries getMaxAndMinFilledCellsQueries,
        SurveyQuotaCellQueries surveyQuotaCellQueries,
        QuotaBalancingQueries quotaBalancingQueries,
        ILogger<QuotaBalancingService>  logger,
        QuotaBalancingSettingsProvider quotaBalancingSettingsProvider,
        ContextInfoQueries contextInfoQueries,
        ISqlConnectionProvider sqlConnectionProvider,
        ActivityLogService activityLogService)
    {
        _surveyQueries = surveyQueries;
        _aggregatedSurveyQueries = aggregatedSurveyQueries;
        _promotionHistoryQueries = promotionHistoryQueries;
        _getMaxAndMinFilledCellsQueries = getMaxAndMinFilledCellsQueries;
        _surveyQuotaCellQueries = surveyQuotaCellQueries;
        _quotaBalancingQueries = quotaBalancingQueries;
        _logger = logger;
        _quotaBalancingSettingsProvider = quotaBalancingSettingsProvider;
        _contextInfoQueries = contextInfoQueries;
        _sqlConnectionProvider = sqlConnectionProvider;
        _activityLogService = activityLogService;
    }

    internal int MaxCellsCount(int companyId)
    {
        return _quotaBalancingSettingsProvider.MaxCellsCount(companyId);
    }

    public async Task<QuotaBalancingResult> BalanceQuotaIfNeeded(int companyId, int surveyId, string projectId, TimeSpan period, List<BvQuotaBalancingEntity> quotas)
    {
        var evt = new QuotaBalancingEvent(companyId, surveyId, projectId);

        var stopwatch = Stopwatch.StartNew();

        var result = new QuotaBalancingResult();

        var quotaId2Quota = quotas.ToDictionary(x => x.QuotaId);
        var promotionCoefficient = quotaId2Quota.First().Value.PromotionCoefficient;

        var stat = await _aggregatedSurveyQueries.GetBySurveyId(companyId, surveyId);

        //calculate count of completed and processed calls per period
        var completedCallsCountInPeriod = (float)stat.StrikeRate / 60 * (float)period.TotalMinutes * promotionCoefficient;
        var processedCallsCountInPeriod = (float)stat.CountCalls / 60 * (float)period.TotalMinutes * promotionCoefficient;
        var completeCoefficient = completedCallsCountInPeriod == 0 ? processedCallsCountInPeriod : processedCallsCountInPeriod / completedCallsCountInPeriod;

        evt.Details.AddTiming("Calculate survey statistics");

        // is survey active
        if (processedCallsCountInPeriod > 0)
        {
            //Get top (N) RANDOM lowest filled cells (cells where max(value) - value > threshold); N = MaxCellsCount 

            var survey = await _surveyQueries.GetById(companyId, surveyId);
            var cells = GetCellsToPromote(companyId, survey.ProjectId, quotas, completeCoefficient);

            evt.Details.AddTiming("Get top (N) RANDOM lowest filled cells");

            var totalCallsCountNeededToPromote = cells.Sum(x => x.CallsCountNeededToPromote);
            var totalCallsCountAvailableToPromote = processedCallsCountInPeriod;

            foreach (var cell in cells)
            {
                var proportion = Math.Min(totalCallsCountAvailableToPromote / totalCallsCountNeededToPromote, 1);

                //calculate count of call we should promote for current cell
                var cellCallsCountToPromote = (int)Math.Round(cell.CallsCountNeededToPromote * proportion);

                int promotedCallsCount = 0;
                string cellInfo = "Unknown";
                try
                {
                    cellInfo = await GetCellInfo(companyId, surveyId, cell.QuotaId, cell.CellId);

                    if (cellCallsCountToPromote > 0)
                    {
                        promotedCallsCount = await PromoteCell(
                            companyId,
                            surveyId,
                            cell.QuotaId,
                            cell.CellId,
                            cellCallsCountToPromote,
                            period,
                            quotaId2Quota[cell.QuotaId].Priority);
                    }
                    else
                    {
                        _logger.LogWarning($"QuotaBalancing: Negative number of call to promote: completedCallsCountInPeriod={completedCallsCountInPeriod}, processedCallsCountInPeriod={processedCallsCountInPeriod}, " +
                                             $"CC={completeCoefficient}, totalCallsCountNeededToPromote={totalCallsCountNeededToPromote}, totalCallsCountAvailableToPromote={totalCallsCountAvailableToPromote}, " +
                                             $"proportion={proportion}, CallsCountNeededToPromote={cell.CallsCountNeededToPromote}");
                    }

                    totalCallsCountNeededToPromote -= cell.CallsCountNeededToPromote;
                    totalCallsCountAvailableToPromote -= promotedCallsCount;

                    evt.Details.AddTiming($"PromoteCell QuotaId={cell.QuotaId} Cell(ID = {cell.CellId}, Info={cellInfo}), NeededCalls = {cell.CallsCountNeededToPromote}, PromotingCalls={cellCallsCountToPromote}, PromotedCalls={promotedCallsCount}");

                    await _promotionHistoryQueries.Insert(
                        companyId,
                        new BvPromotionHistoryEntity
                        {
                            SurveyId = surveyId,
                            QuotaName = cell.QuotaName,
                            CellId = cell.CellId,
                            FiredTime = DateTime.UtcNow,
                            PromotedCallsCount = promotedCallsCount,
                            CallsToPromoteCount = cellCallsCountToPromote,
                            CellInfo = cellInfo
                        });
                }
                catch (Exception ex)
                {
                    _logger.ErrorException(ex, $"BalanceQuotaIfNeeded surveyId:{surveyId}, quotaId:{cell.QuotaId}, cellId:{cell.CellId}, NeededCalls = {cell.CallsCountNeededToPromote}, PromotingCalls={cellCallsCountToPromote}, PromotedCalls={promotedCallsCount}");
                }

                result.TotalPromotedCalls += promotedCallsCount;

                evt.Details.PromotedCells.Add(
                    new QuotaBalancingEventParameters.PromotedCell
                    {
                        QuotaId = cell.QuotaId,
                        CellId = cell.CellId,
                        CellInfo = cellInfo,
                        Count = promotedCallsCount
                    });
            }
        }

        result.ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;

        evt.Finish();
        await _activityLogService.SaveAsync(evt);

        return result;
    }

    private async Task<string> GetCellInfo(int companyId, int surveyId, int quotaId, int cellId)
    {
        BvSurveyQuotaCellEntity cell = await _surveyQuotaCellQueries.TryGetById(companyId, surveyId, quotaId, cellId);

        return cell.Data.FieldValues.Select(x => $"{x.Field}={x.Value}").JoinInString(", ");
    }

    private PromotedCellEntity[] GetCellsToPromote(int companyId, string projectId, IEnumerable<BvQuotaBalancingEntity> quotas, float processedCallsCountPerCompletedCall)
    {
        using var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

        var maxCellCount = MaxCellsCount(companyId);
        var cells = quotas.SelectMany(quota =>
            _getMaxAndMinFilledCellsQueries.ExecuteEntityList(quota.QuotaId, quota.QuotaName, surveyConnectionInfo, maxCellCount,
                processedCallsCountPerCompletedCall, quota.PromotionThreshold));
        var cellsToPromote = cells.Select(cell => new { CellInfo = cell, Order = Randomizer.Next() })
            .OrderByDescending(x => x.CellInfo.Priority)
            .ThenBy(x => x.Order)
            .Select(x => x.CellInfo)
            .ToArray();
        
        return cellsToPromote;
    }

    internal async Task<int> PromoteCell(int companyId, int surveyId, int quotaId, int cellId, int promotedCallsCount, TimeSpan totalRunPeriod, int promotionPriority)
    {
        await _contextInfoQueries.WriteContextInfo(companyId, 0, OperationType.PromoteCall, 0);
        return await _promotionHistoryQueries.PromoteCalls(companyId, surveyId, quotaId, cellId, promotedCallsCount, totalRunPeriod, promotionPriority);
    }
}