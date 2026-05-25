using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.SurveyDesign.Model.Quotas;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class QuotaCellsService
{
    private readonly QuotaCellsQueries _quotaCellsQueries;
    private readonly SeQuotaQueries _seQuotaQueries;
    private readonly QuotasQueries _quotasQueries;
    private readonly IAuthoringService _authoringService;
    private readonly ActivityLogService _activityLogService;
    private readonly QuotaBalancingQueries _quotaBalancingQueries;
    private readonly SurveyQuestionService _surveyQuestionService;
    private readonly ITimezoneService _timezoneService;

    public QuotaCellsService(QuotaCellsQueries quotaCellsQueries, SeQuotaQueries seQuotaQueries, 
        QuotasQueries quotasQueries, IAuthoringService authoringService, ActivityLogService activityLogService, QuotaBalancingQueries quotaBalancingQueries, SurveyQuestionService surveyQuestionService, ITimezoneService timezoneService)
    {
        _quotaCellsQueries = quotaCellsQueries;
        _seQuotaQueries = seQuotaQueries;
        _quotasQueries = quotasQueries;
        _authoringService = authoringService;
        _activityLogService = activityLogService;
        _quotaBalancingQueries = quotaBalancingQueries;
        _surveyQuestionService = surveyQuestionService;
        _timezoneService = timezoneService;
    }

    public async Task<IQueryable<QuotaCellWithAggregatedData>> GetQuotaCells(int companyId, string projectId, int surveyId, bool withCallData, bool withDailyAchievedCount)
    {
        await LoadQuotaCellsFromSurveyDatabase(companyId, projectId, surveyId);
        return _quotaCellsQueries.GetQuotaCellsWithAggregatedData(surveyId, withCallData, withDailyAchievedCount ? await GetStartOfTheDayForDefaultCallCenter(companyId) : null);
    }

    public async Task UpdateQuotaCellsLimits(int companyId, string projectId, int surveyId, PatchQuotaCellLimit[] quotaCells)
    {
        var quotas = await _quotasQueries.GetQuotas(companyId, surveyId);
        foreach (var quota in quotaCells.GroupBy(x => x.QuotaId))
        {
            var quotaName = quotas.Single(x => x.Id == quota.Key).Name;
            
            var evt = new UpdateQuotaLimitsEvent(surveyId, projectId, quota.Key, quotaName, quota.Select(x=>x.CellId), quota.Select(x=>x.Limit));
           
            var quotaList = await _authoringService.GetQuotaList(projectId, quotaName);
            
            foreach (var quotaCell in quota)
            {
                var quotaRow = quotaList.QuotaRows.FirstOrDefault(x => x.QuotaRowId == quotaCell.CellId);
                if (quotaRow != null)
                {
                    quotaRow.Target = quotaCell.Limit;
                }
            }

            await _authoringService.UpdateQuotaList(projectId, quotaName, quotaList);
            await _authoringService.SynchronizeQuota(projectId, quotaName);
            
            await _activityLogService.SaveAsync(evt);
        }
    }
    
    public async Task UpdateQuotaCellsDisabledState(int companyId, string projectId, int surveyId, PatchQuotaCellDisabledState[] quotaCells)
    {
        var quotas = await _quotasQueries.GetQuotas(companyId, surveyId);
        foreach (var quota in quotaCells.GroupBy(x => x.QuotaId))
        {
            var quotaName = quotas.Single(x => x.Id == quota.Key).Name;
            
            ManagementActivityEvent<UpdateQuotaDisableCellFlagsEventParameters> evt =  quota.FirstOrDefault() != null && quota.FirstOrDefault()!.IsDisabled 
                ? new CloseQuotaCellsEvent(surveyId, projectId, quota.Key, quotaName, quota.Select(x=>x.CellId)) 
                : new OpenQuotaCellsEvent(surveyId, projectId, quota.Key, quotaName, quota.Select(x=>x.CellId));
           
            var quotaList = await _authoringService.GetQuotaList(projectId, quotaName);
            
            foreach (var quotaCell in quota)
            {
                var quotaRow = quotaList.QuotaRows.FirstOrDefault(x => x.QuotaRowId == quotaCell.CellId);
                if (quotaRow != null)
                {
                    quotaRow.IsDisabled = quotaCell.IsDisabled;
                }
            }

            await _authoringService.UpdateQuotaList(projectId, quotaName, quotaList);
            await _authoringService.SynchronizeQuota(projectId, quotaName);
            
            await _activityLogService.SaveAsync(evt);
        }
    }
    
    public async Task UpdateQuotaCellsBalancingPriority(int companyId, string projectId, int surveyId, PatchQuotaCellBalancingPriority[] quotaCells)
    {
        var balancedQuotas = await _quotaBalancingQueries.GetBalancedQuotas(companyId, surveyId);
        foreach (var quota in quotaCells.GroupBy(x => x.QuotaId))
        {
            var quotaName = balancedQuotas.SingleOrDefault(x => x.QuotaId == quota.Key)?.QuotaName;
            
            if (quotaName == null) continue;

            var evt = new UpdateQuotaBalancingPriorityEvent(surveyId, projectId, quota.Key, quotaName, quota.Select(x=>x.CellId), quota.Select(x=>x.BalancingPriority));
           
            var quotaList = await _authoringService.GetQuotaList(projectId, quotaName);
            
            foreach (var quotaCell in quota)
            {
                var quotaRow = quotaList.QuotaRows.FirstOrDefault(x => x.QuotaRowId == quotaCell.CellId);
                if (quotaRow != null)
                {
                    quotaRow.Priority = (AuthoringService.QuotaLimitPriority?)quotaCell.BalancingPriority;
                }
            }

            await _authoringService.UpdateQuotaList(projectId, quotaName, quotaList);
            await _authoringService.SynchronizeQuota(projectId, quotaName);
            
            await _activityLogService.SaveAsync(evt);
        }
    }

    public async Task SetQuotasBalancingPriority(string projectId, List<QuotaCellWithAggregatedData> quotaCells, List<BvQuotaBalancing> balancedQuotas)
    {
        if (quotaCells.Count == 0) return;

        var quotaCellsWithBalancingPriority = await _seQuotaQueries.GetQuotaCellsWithBalancingPriority(projectId, quotaCells, balancedQuotas);

        foreach (var quotaCell in quotaCells)
        {
            if (!quotaCellsWithBalancingPriority.ContainsKey(quotaCell.QuotaName)) continue;
            var cellIndex = quotaCellsWithBalancingPriority[quotaCell.QuotaName].FindLastIndex(x => x.CellId == quotaCell.CellId);

            if (cellIndex != -1)
            {
                quotaCell.BalancingPriority = (QuotaLimitPriority)quotaCellsWithBalancingPriority[quotaCell.QuotaName][cellIndex].BalancingPriority;
            }
        }
    }

    private async Task LoadQuotaCellsFromSurveyDatabase(int companyId, string projectId, int surveyId)
    {
        var quotas = await _quotasQueries.GetQuotas(companyId, surveyId);

        foreach (var quota in quotas)
        {
            var seQuota = await _seQuotaQueries.GetQuotaById(projectId, surveyId, quota.Id);
            var cells = await _seQuotaQueries.GetAllCellsByQuota(projectId, surveyId, quota.Id, seQuota.Data.FieldNames.ToList());
            await _quotaCellsQueries.MergeCellsCountersData(companyId, cells);
        }
    }

    public async Task<List<QuotaCellWithAggregatedData>> PopulateWithAnswers(string projectId, List<QuotaCellWithAggregatedData> quotaCells)
    {
        var result = new List<QuotaCellWithAggregatedData>();
        var uniqueQuotaFields = quotaCells
            .SelectMany(x => x.Criteria.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Split("=")[0]))
            .Distinct();

        var questionsWithAnswers = (await _surveyQuestionService.GetSurveyQuestions(projectId, false, uniqueQuotaFields, CancellationToken.None)).ToList();

        foreach (var quotaCell in quotaCells)
        {
            quotaCell.CriteriaWithLabels = quotaCell.Criteria.Split(new[] { "; " }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(part => {
                        var splitPart = part.Split('=');
                        var field = splitPart[0];
                        var value = splitPart[1];
                        var answer = questionsWithAnswers.FirstOrDefault(x => x.Id == field)
                            ?.Answers.FirstOrDefault(a => a.Code == value)?.Text;
                        return $"{field}={RemoveHtmlTags(answer)}";
                    }).ToArray();
            result.Add(quotaCell);
        }

        return result;
    }
    
    public string RemoveHtmlTags(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        // This regular expression matches any HTML tags.
        string pattern = @"<.*?>";
        string result = Regex.Replace(input, pattern, string.Empty);
        
        return result;
    }
    
    private async Task<DateTime> GetStartOfTheDayForDefaultCallCenter(int companyId)
    {
        var defaultTimezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
        var startDateOfCallCenterLocalTime = (await _timezoneService.ConvertTimeFromUtc(companyId, defaultTimezoneId, DateTime.UtcNow)).Date;
        return await _timezoneService.ConvertTimeToUtc(companyId, defaultTimezoneId, startDateOfCallCenterLocalTime); 
    }
    
}