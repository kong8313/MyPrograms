using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Infrastructure.Settings;

[assembly: InternalsVisibleTo("Confirmit.Cati.Agent.xIntegrationTests")]
namespace Confirmit.Cati.Agent.BackgroundTasks;

public class QuotaBalancingBackgroundTask : CompanyBackgroundTask
{
    private readonly IQuotaBalancingService _quotaBalancingService;
    private readonly QuotaBalancingQueries _quotaBalancingQueries;
    private readonly QuotaBalancingSettingsProvider _quotaBalancingSettingsProvider;
    private readonly IWaitingService _waitingService;

    public QuotaBalancingBackgroundTask(
        IQuotaBalancingService quotaBalancingService,
        QuotaBalancingQueries quotaBalancingQueries,
        IServiceProvider serviceProvider,
        QuotaBalancingSettingsProvider quotaBalancingSettingsProvider,
        IWaitingService waitingService)
        : base(serviceProvider)
    {
        _quotaBalancingService = quotaBalancingService;
        _quotaBalancingQueries = quotaBalancingQueries;
        _quotaBalancingSettingsProvider = quotaBalancingSettingsProvider;
        _waitingService = waitingService;
    }

    private TimeSpan TotalRunPeriod(int companyId)
    {
        return _quotaBalancingSettingsProvider.TotalPeriod(companyId);
    }

    private TimeSpan MinWaitingTimeBetweenPromotions(int companyId)
    {
        return _quotaBalancingSettingsProvider.MinDelay(companyId);
    }

    protected override TimeSpan SleepTimeout => TimeSpan.FromSeconds(15);

    protected override string ResourceName => "QuotaBalancing.Agent";

    protected override string Owner => "QuotaBalancingThread.Agent";

    private async Task<TimeSpan> BalanceSurveyQuotasIfNeeded(int companyId, int surveyId, string projectId, List<BvQuotaBalancingEntity> quotas)
    {
        var quotaBalancingResult = await _quotaBalancingService.BalanceQuotaIfNeeded(companyId, surveyId, projectId, TotalRunPeriod(companyId), quotas);

        return TimeSpan.FromMilliseconds(quotaBalancingResult.ElapsedMilliseconds);
    }

    internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
    {
        var evt = new QuotaBalancingThreadEvent();

        var remainingTime = TotalRunPeriod(companyId);
        var minWaitingTimeBetweenPromotionsInMs = MinWaitingTimeBetweenPromotions(companyId).TotalMilliseconds;

        var allBalancedSurveys = (await _quotaBalancingQueries.GetAllBalancingQuotas(companyId))
            .GroupBy(x => x.SurveyId)
            .ToList();

        evt.Details.AddTiming("GetBalancingQuota");

        TimeSpan totalBalancingTime = TimeSpan.Zero;

        if (!allBalancedSurveys.Any())
        {
            await _waitingService.Wait(remainingTime, cancellationToken);
            evt.Details.AddTiming("Waiting");
        }
        else
        {
            int countOfProcessedSurveys = 0;
            int countOfRemainingSurveys = allBalancedSurveys.Count;

            foreach (var surveyBalancedQuotas in allBalancedSurveys)
            {
                var projectId = surveyBalancedQuotas.First(x=> x.SurveyId == surveyBalancedQuotas.Key).ProjectId;
                var balanceTime = await BalanceSurveyQuotasIfNeeded(companyId, surveyBalancedQuotas.Key, projectId, surveyBalancedQuotas.ToList());

                countOfProcessedSurveys++;
                countOfRemainingSurveys--;

                var quotaIds = string.Join(",", surveyBalancedQuotas.Select(x => x.QuotaId));
                evt.Details.AddTiming($"Balance QuotaIds[{quotaIds}] for survey {surveyBalancedQuotas.Key}");

                totalBalancingTime += balanceTime;
                remainingTime -= balanceTime;

                var averageBalanceTimeInMs = totalBalancingTime.TotalMilliseconds / countOfProcessedSurveys;

                var remainingTimeInMs = remainingTime.TotalMilliseconds;
                var remainingBalancingTimeInMs = countOfRemainingSurveys * averageBalanceTimeInMs;
                var remainingWaitingTimeInMs = remainingTimeInMs - remainingBalancingTimeInMs;
                var waitingTimeInMs = remainingWaitingTimeInMs / (countOfRemainingSurveys + 1);

                var waitingTime = TimeSpan.FromMilliseconds(Math.Max(waitingTimeInMs, minWaitingTimeBetweenPromotionsInMs));

                if (!await _waitingService.Wait(waitingTime, cancellationToken)) break;

                remainingTime -= waitingTime;

                evt.Details.AddTiming("Waiting");
            }
        }

        evt.Duration = totalBalancingTime;

        evt.Finish();
        await ActivityLog.SaveAsync(evt);
    }
}