using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Databases;
using Confirmit.Locking;
using Confirmit.NetCore.Cati.Framework.Common;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaStateService
{
    private readonly SystemSettingsProvider _systemSettingsProvider;
    private readonly SeQuotaQueries _seQuotaQueries;
    private readonly QuotasQueries _quotasQueries;
    private readonly QuotaCellsQueries _quotaCellsQueries;
    private readonly SurveysQueries _surveyQueries;
    private readonly InterviewQuotaCellService _interviewQuotaCellService;
    private readonly QuotaCellsUpdater _quotaCellUpdater;
    private readonly AsyncOperationService _asyncOperationService;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
        
    public QuotaStateService(
        SystemSettingsProvider systemSettingsProvider,
        SeQuotaQueries seQuotaQueries,
        QuotasQueries quotasQueries,
        SurveysQueries surveyQueries,
        InterviewQuotaCellService interviewQuotaCellService,
        QuotaCellsUpdater quotaCellsUpdater,
        AsyncOperationService asyncOperationService,
        IUserInfoProvider userInfoProvider,
        ISqlConnectionProvider sqlConnectionProvider, 
        QuotaCellsQueries quotaCellsQueries)
    {
        _systemSettingsProvider = systemSettingsProvider;
        _seQuotaQueries = seQuotaQueries;
        _quotasQueries = quotasQueries;
        _surveyQueries = surveyQueries;
        _interviewQuotaCellService = interviewQuotaCellService;
        _quotaCellUpdater = quotaCellsUpdater;
        _asyncOperationService = asyncOperationService;
        _userInfoProvider = userInfoProvider;
        _sqlConnectionProvider = sqlConnectionProvider;
        _quotaCellsQueries = quotaCellsQueries;
    }

    public async Task OnQuotaCellsStateChanged(int companyId, int surveySid, int quotaSid, List<QuotaCellCountersState> quotaCellsCountersStates)
    {
        if (quotaCellsCountersStates.Count > _systemSettingsProvider.MaxQuestionsPerQuota)
        {
            await OnQuotaUpdate(companyId, surveySid, quotaSid);
        }
        else
        {
            foreach (var cellState in quotaCellsCountersStates)
            {
                var quotaCellState = GetState(cellState.ActualCounters);
                if (quotaCellState == QuotaCellState.OptimisticallyClosed)
                {
                    if (_systemSettingsProvider.FcdAlgorithmType == FcdAlgorithmType.DisableCallsWithReenabling)
                    {
                        await OnQuotaCellChanged(companyId, 
                            surveySid,
                            quotaSid,
                            cellState.CellId,
                            quotaCellState);
                    }
                }
                else
                {
                    await OnQuotaCellChanged(companyId,
                        surveySid,
                        quotaSid,
                        cellState.CellId,
                        quotaCellState);
                }
            }
        }
    }
    
    private async Task OnQuotaCellChanged(int companyId, int surveyId, int quotaId, int cellId, QuotaCellState state)
    {
        var isOpen = state == QuotaCellState.PessimisticallyOpened;

        List<int> openedCellsIds;
        List<int> closedCellsIds;
        using var appLock = await new AppLockFactory().CreateLockAsync(
            DatabaseLockTimeoutsAndResourceNames.GetFcdResourceName(surveyId), companyId.ToString(),
            AppLockAsync.LockType.Exclusive, DbLib.GetCatiConnectInfo(companyId), CancellationToken.None, 360);
        try
        {
            var result = await ImportSurveyQuotaCell(companyId, surveyId, quotaId, cellId);
            openedCellsIds = result.OpenedAnyCellsIds;
            closedCellsIds = result.ClosedAnyCellsIds;
        }
        finally
        {
            await appLock.Release(CancellationToken.None);
        }

        var quota = await _quotasQueries.TryGetQuotaById(companyId, surveyId, quotaId);
        var cell = await _quotaCellsQueries.TryGetCellById(companyId, surveyId, quotaId, cellId);

        if (isOpen)
        {
            openedCellsIds.Add(cellId);
            await OpenCell(surveyId, quotaId, openedCellsIds, quota, cell);
        }

        if (state == QuotaCellState.OptimisticallyClosed || state == QuotaCellState.PessimisticallyClosed)
        {
            closedCellsIds.Add(cellId);
            await CloseCell(surveyId, quotaId, closedCellsIds, quota, cell);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="surveyId"></param>
    /// <param name="quotaId"></param>
    /// <param name="cellsIds">If whole quota is updated then cfCellId = 0</param>
    /// <param name="quota"></param>
    /// <param name="cell"></param>
    private async Task CloseCell(int surveyId, int quotaId, List<int> cellsIds, BvSurveyQuota quota,
        BvSurveyQuotaCell cell)
    {
        var batchParameters = new FilteredByClosedQuotaCellBatchParameters(surveyId, quotaId, cellsIds);

        IAsyncOperationParameters parameters;
        string title;

        switch (_systemSettingsProvider.FcdAlgorithmType)
        {
            case FcdAlgorithmType.DeleteCalls:
                parameters = new DeleteCallsParameters
                {
                    SurveyId = surveyId,
                    NewITS = (int)CallOutcome.FilteredByCallDelivery,
                    BatchParameters = batchParameters
                };

                if (quota != null && cell != null)
                {
                    title = $"Delete calls for closed quota \"{quota.Name}\" cell \"{GetCellInformation(cell)}\"";
                }
                else
                {
                    title = "Delete calls for closed quota cell";
                }

                break;

            case FcdAlgorithmType.DisableCallsWithReenabling:
                parameters = new EnableCallsParameters
                {
                    SurveyId = surveyId,
                    EnablingState = false,
                    BatchParameters = batchParameters,
                    IsFcdOperation = true
                };

                if (quota != null && cell != null)
                {
                    title = $"Disable calls for closed quota \"{quota.Name}\" cell \"{GetCellInformation(cell)}\"";
                }
                else
                {
                    title = "Disable calls for closed quota cell";
                }

                break;

            default:
                throw new NotImplementedException();
        }

        await _asyncOperationService.Enqueue(
            title, false, parameters, AsyncOperationPriority.Normal, _userInfoProvider.UserName);
    }

    private static string GetCellInformation(BvSurveyQuotaCell cell)
    {
        return string.Join(", ", cell.Data.FieldValues.Select(x => $"{x.Field}={x.Value}"));
    }

    private async Task OpenCell(int surveyId, int quotaId, List<int> cellIds, BvSurveyQuota quota,
        BvSurveyQuotaCell cell)
    {
        var batchParameters = new FilteredByOpenedQuotaCellBatchParameters(surveyId, quotaId, cellIds);

        IAsyncOperationParameters parameters;
        string title;

        switch (_systemSettingsProvider.FcdAlgorithmType)
        {
            case (int)FcdAlgorithmType.DeleteCalls:
                return;

            case FcdAlgorithmType.DisableCallsWithReenabling:
                parameters = new UpdateFcdStatusOfCallsParameters
                {
                    SurveyId = surveyId,
                    BatchParameters = batchParameters
                };

                if (quota != null && cell != null)
                {
                    title =
                        $"Update FCD state of calls for opened quota \"{quota.Name}\" cell \"{GetCellInformation(cell)}\"";
                }
                else
                {
                    title = "Update FCD state of calls for opened quota cell";
                }

                break;

            default:
                throw new NotImplementedException();
        }

        await _asyncOperationService.Enqueue(
            title, false, parameters, AsyncOperationPriority.Normal, _userInfoProvider.UserName);
    }

    private async Task OnQuotaUpdate(int companyId, int surveyId, int quotaId)
    {
        using var appLock = await new AppLockFactory().CreateLockAsync(
            DatabaseLockTimeoutsAndResourceNames.GetFcdResourceName(surveyId), companyId.ToString(),
            AppLockAsync.LockType.Exclusive, DbLib.GetCatiConnectInfo(companyId), CancellationToken.None, 360);
        try
        {
            await ImportSurveyQuota(companyId, surveyId, quotaId);
        }
        finally
        {
            await appLock.Release(CancellationToken.None);
        }

        await EnqueueCallManagementOperationOnQuotaUpdate(companyId, surveyId, quotaId);
    }

    private async Task EnqueueCallManagementOperationOnQuotaUpdate(int companyId, int surveyId, int quotaId)
    {
        IAsyncOperationParameters parameters;
        string title;

        var quota = quotaId > 0 ? await _quotasQueries.TryGetQuotaById(companyId, surveyId, quotaId) : null;

        switch (_systemSettingsProvider.FcdAlgorithmType)
        {
            case FcdAlgorithmType.DeleteCalls:

                parameters = new DeleteCallsParameters
                {
                    SurveyId = surveyId,
                    NewITS = (int)CallOutcome.FilteredByCallDelivery,
                    BatchParameters = new FilteredByClosedQuotaCellBatchParameters(surveyId, quotaId, new List<int>())
                };

                title = quota != null
                    ? $"Delete calls for closed quota \"{quota.Name}\" cells"
                    : "Delete calls for closed quota cells";

                break;

            case FcdAlgorithmType.DisableCallsWithReenabling:

                parameters = new UpdateFcdStatusOfCallsParameters
                    {
                        SurveyId = surveyId,
                        BatchParameters = new FilteredBatchParameters(surveyId, 0, 0, CallStates.All, null)
                    };

                title = quota != null
                    ? $"Update status of calls on quota \"{quota.Name}\" update"
                    : "Update status of calls";

                break;

            default:
                throw new NotImplementedException();
        }

        await _asyncOperationService.Enqueue(
            title, false, parameters, AsyncOperationPriority.Normal, _userInfoProvider.UserName);
    }

    private async Task<QuotaCellsUpdateResult> ImportSurveyQuotaCell(int companyId, int surveyId, int quotaId, int cellId)
    {
        var survey = await _surveyQueries.GetSurveyById(companyId, surveyId);
        //check where is quota storage
        if (survey.IsQuotaInCatiDb != true) return new QuotaCellsUpdateResult();

        string projectId = await _surveyQueries.GetProjectIdById(companyId, surveyId);
        var quota = await _seQuotaQueries.GetQuotaById(projectId, surveyId, quotaId);
        var quotaCell = await _seQuotaQueries.GetCellById(projectId, surveyId, quotaId, cellId, quota.Data.FieldNames.ToList());

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var transaction = connection.BeginTransaction();
        
        await _quotaCellsQueries.MergeCell(quotaCell, connection, transaction);
        var result = await _quotaCellUpdater.UpdateQuotaCells(companyId, surveyId, quotaId, connection, transaction);

        await transaction.CommitAsync();

        return result;
    }

    private async Task ImportSurveyQuota(int companyId, int surveyId, int quotaId)
    {
        var survey = await _surveyQueries.GetSurveyById(companyId, surveyId);
        //check where is quota storage
        if (survey.IsQuotaInCatiDb != true) return;

        string projectId = await _surveyQueries.GetProjectIdById(companyId, surveyId);
        var quota = await _seQuotaQueries.GetQuotaById(projectId, surveyId, quotaId);
        var quotaCells = (await _seQuotaQueries.GetAllCellsByQuota(
            projectId, surveyId, quotaId, quota.Data.FieldNames.ToList())).ToList();
        
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var transaction = connection.BeginTransaction();
        
        await _quotasQueries.MergeQuota(quota, connection, transaction);
        await _quotaCellsQueries.DeleteCellsByQuotaIds(surveyId, new[] { quotaId }, connection, transaction);
        await _quotaCellsQueries.InsertCells(quotaCells, connection, transaction);
        
        await _quotaCellUpdater.UpdateQuotaCells(companyId, surveyId, quotaId, connection, transaction);
        await _interviewQuotaCellService.Populate(companyId, surveyId, quotaId, connection, transaction);

        await transaction.CommitAsync();
    }

    private static QuotaCellState GetState(QuotaCellCounters counters)
    {
        if (counters.Disabled)
        {
            return QuotaCellState.PessimisticallyClosed;
        }

        if (counters.Counter + counters.LiveCounter < counters.Limit)
        {
            return QuotaCellState.PessimisticallyOpened;
        }

        if (counters.Counter < counters.Limit && counters.Limit <= counters.Counter + counters.LiveCounter &&
            counters.Counter + counters.LiveCounter < counters.LiveLimit)
        {
            return QuotaCellState.OptimisticallyOpened;
        }

        if (counters.Counter < counters.Limit && counters.LiveLimit <= counters.Counter + counters.LiveCounter)
        {
            return QuotaCellState.OptimisticallyClosed;
        }

        if (counters.Counter >= counters.Limit)
        {
            return QuotaCellState.PessimisticallyClosed;
        }

        throw new ArgumentOutOfRangeException();
    }
}