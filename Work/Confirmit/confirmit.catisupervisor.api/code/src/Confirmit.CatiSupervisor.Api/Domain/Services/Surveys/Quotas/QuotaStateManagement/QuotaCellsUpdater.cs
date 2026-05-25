using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaCellsUpdater
{
    private readonly SystemSettingsProvider _systemSettingsProvider;

    private readonly QuotasQueries _quotasQueries;
    private readonly SurveysQueries _surveyQueries;
    private readonly QuotaDatabaseReader _quotaDatabaseReader;
    private readonly QuotaCellsQueries _quotaCellsQueries;

    public QuotaCellsUpdater(
        SystemSettingsProvider systemSettingsProvider,
        QuotasQueries quotasQueries,
        SurveysQueries surveyQueries,
        QuotaDatabaseReader quotaDatabaseReader, QuotaCellsQueries quotaCellsQueries)
    {
        _systemSettingsProvider = systemSettingsProvider;
        _quotasQueries = quotasQueries;
        _surveyQueries = surveyQueries;
        _quotaDatabaseReader = quotaDatabaseReader;
        _quotaCellsQueries = quotaCellsQueries;
    }

    private async Task<Dictionary<string, string[]>> GetPrecodesByFields(
        string[] fields, int surveyId, int quotaId, SqlConnection connection, SqlTransaction transaction)
    {
        var precodesByFields = new Dictionary<string, string[]>();

        foreach (var field in fields)
        {
            var precodes = await _quotaDatabaseReader.GetFieldPrecodes(surveyId, quotaId, field, connection, transaction);
            precodesByFields[field] = precodes.ToArray();
        }

        return precodesByFields;
    }

    public async Task<QuotaCellsUpdateResult> UpdateQuotaCells(
        int companyId, int surveyId, int quotaId, SqlConnection connection, SqlTransaction transaction)
    {
        var quota = await _quotasQueries.TryGetQuotaById(surveyId, quotaId, connection, transaction);
        var isOptimistic = quota.IsOptimistic && _systemSettingsProvider.FcdAlgorithmType == FcdAlgorithmType.DisableCallsWithReenabling;

        string[] fields = (await _quotaDatabaseReader.GetQuotaFields(surveyId, quotaId, connection, transaction)).ToArray();
        var precodesByFields = await GetPrecodesByFields(fields, surveyId, quotaId, connection, transaction);

        var quotaMatrix = new QuotaMatrix(precodesByFields.Values.ToArray());

        var cells = (await _quotaDatabaseReader
            .GetQuotaCells(surveyId, quotaId, fields, isOptimistic, connection, transaction)).ToDictionary(x => x.Id);
        var initialIsOpenValues = cells
            .ToDictionary(entry => entry.Key, entry => entry.Value.IsOpen);

        CalculateCellStatuses(quotaMatrix, cells, isOptimistic);

        await UpdateCells(quotaMatrix, surveyId, quotaId, initialIsOpenValues, connection, transaction);

        return await UpdateAnyCells(companyId, quotaMatrix, fields, quotaId, surveyId, initialIsOpenValues, connection, transaction);
    }

    private void CalculateCellStatuses(QuotaMatrix quotaMatrix, Dictionary<int, QuotaCellInfo> cells, bool isOptimistic)
    {
        foreach (var cell in cells.Values)
        {
            if (cell.Id > 0)
            {
                cell.IsOpen = cell.Limit > cell.Counter;

                if (cell.IsOpen && isOptimistic)
                    cell.IsOpen = cell.LiveLimit > (cell.Counter + cell.LiveCounter);

                if (cell.IsDisabled)
                    cell.IsOpen = false;

                quotaMatrix[cell.Key] = cell;
                if (cell.IsOpen)
                    OnCellChanged(quotaMatrix, cell);
            }
        }
    }

    private async Task<QuotaCellsUpdateResult> UpdateAnyCells(
        int companyId, QuotaMatrix quotaMatrix, string[] fields, int quotaId, int surveyId,
        Dictionary<int, bool> initialIsOpenValues, SqlConnection connection, SqlTransaction transaction)
    {
        var openedAnyCellIds = new List<int>();
        var closedAnyCellIds = new List<int>();

        int anyCellId = -1;
        var anyCells = new List<BvSurveyQuotaCell>();
        foreach (var cell in quotaMatrix.Cells)
        {
            if (cell.Key.Contains(null))
            {
                var fieldValues = new List<QuotaCellFieldValue>();
                for (int i = 0; i < fields.Length; i++)
                {
                    var fieldValue = new QuotaCellFieldValue {
                        Field = fields[i],
                        Value = cell.Key[i] ?? string.Empty
                    };

                    fieldValues.Add(fieldValue);
                }

                var anyCell = new BvSurveyQuotaCell {
                    CellId = anyCellId--,
                    QuotaId = quotaId,
                    SurveyId = surveyId,
                    Counter = cell.Counter,
                    IsDisabled = cell.IsDisabled,
                    LiveLimit = cell.LiveLimit,
                    LiveCounter = cell.LiveCounter,
                    IsOpen = cell.IsOpen,
                    Limit = cell.Limit,
                    Data = new QuotaCellData {
                        FieldValues = fieldValues.ToArray()
                    }
                };

                anyCells.Add(anyCell);

                if (initialIsOpenValues.ContainsKey(anyCell.CellId))
                {
                    if (initialIsOpenValues[anyCell.CellId] != anyCell.IsOpen)
                    {
                        if (anyCell.IsOpen)
                        {
                            openedAnyCellIds.Add(anyCell.CellId);
                        }
                        else
                        {
                            closedAnyCellIds.Add(anyCell.CellId);
                        }
                    }
                }
            }
        }

        await MergeAnyCells(companyId, surveyId, quotaId, anyCells, connection, transaction);

        return new QuotaCellsUpdateResult {
            OpenedAnyCellsIds = openedAnyCellIds,
            ClosedAnyCellsIds = closedAnyCellIds
        };
    }

    public async Task MergeAnyCells(
        int companyId, int surveyId, int quotaId, List<BvSurveyQuotaCell> cells, SqlConnection connection, SqlTransaction transaction)
    {
        var changedCells = GetCellsDictionary(cells);
        var existedCells = GetCellsDictionary(
            (await _quotaCellsQueries.GetCells(surveyId, quotaId, connection, transaction)).Where(o => o.CellId < 0).ToList());

        var cellsToUpdate = new List<BvSurveyQuotaCell>();
        var cellIdsForDeletion = new List<int>();

        foreach (var cell in existedCells)
        {
            if (!changedCells.ContainsKey(cell.Key))
            {
                cellIdsForDeletion.Add(cell.Value.CellId);
            }
        }

        foreach (var cell in changedCells)
        {
            if (!existedCells.ContainsKey(cell.Key) || !AreCellsEqual(existedCells[cell.Key], cell.Value))
            {
                cellsToUpdate.Add(cell.Value);
            }
        }

        if (cellsToUpdate.Count > 0)
        {
            await _quotaCellsQueries.MergeCells(cellsToUpdate, connection, transaction);
        }

        if (cellIdsForDeletion.Count > 0)
        {
            await _quotaCellsQueries.DeleteCellsByIds(surveyId, quotaId, cellIdsForDeletion, connection, transaction);
        }
    }

    private Dictionary<string, BvSurveyQuotaCell> GetCellsDictionary(List<BvSurveyQuotaCell> cells)
    {
        return cells.ToDictionary(GetKeyForSurveyQuotaCellEntity);
    }

    private string GetKeyForSurveyQuotaCellEntity(BvSurveyQuotaCell cell)
    {
        return $"{cell.SurveyId}_{cell.QuotaId}_{cell.CellId}";
    }

    private bool AreCellsEqual(BvSurveyQuotaCell cell1, BvSurveyQuotaCell cell2)
    {
        return cell1.SurveyId == cell2.SurveyId && cell1.QuotaId == cell2.QuotaId && cell1.CellId == cell2.CellId &&
               cell1.Counter == cell2.Counter && cell1.Limit == cell2.Limit && cell1.LiveCounter == cell2.LiveCounter &&
               cell1.LiveLimit == cell2.LiveLimit && cell1.IsDisabled == cell2.IsDisabled && cell1.IsOpen == cell2.IsOpen && cell1.XmlData == cell2.XmlData;
    }

    private async Task UpdateCells(
        QuotaMatrix quotaMatrix, int surveyId, int quotaId,
        Dictionary<int, bool> initialIsOpenValues, SqlConnection connection, SqlTransaction transaction)
    {
        var openedCellIds = new List<int>();
        var closedCellIds = new List<int>();

        foreach (var cell in quotaMatrix.Cells)
        {
            if (cell.Key.Contains(null) == false)
            {
                if (initialIsOpenValues[cell.Id] != cell.IsOpen)
                {
                    if (cell.IsOpen)
                    {
                        openedCellIds.Add(cell.Id);
                    }
                    else
                    {
                        closedCellIds.Add(cell.Id);
                    }
                }
            }
        }

        await OpenCells(surveyId, quotaId, openedCellIds, connection, transaction);
        await CloseCells(surveyId, quotaId, closedCellIds, connection, transaction);
    }

    private async Task OpenCells(int surveyId, int quotaId, List<int> openedCellIds, SqlConnection connection, SqlTransaction transaction)
    {
        await _quotaCellsQueries.UpdateCellsState(surveyId, quotaId, openedCellIds, true, connection, transaction);
    }

    private async Task CloseCells(int surveyId, int quotaId, List<int> openedCellIds, SqlConnection connection, SqlTransaction transaction)
    {
        await _quotaCellsQueries.UpdateCellsState(surveyId, quotaId, openedCellIds, false, connection, transaction);
    }

    private void OnCellChanged(QuotaMatrix quotaMatrix, QuotaCellInfo cell)
    {
        string[] key = cell.Key.ToArray(); // copy key

        if (cell.IsOpen)
        {
            //
            // if cell is being opened, then we should check parent dimensions on opening
            // 
            for (int index = 0; index < key.Length; index++)
            {
                // save current value for dimension
                string field = key[index];

                // if already unrecorded, then nothing to do
                if (field == null)
                    continue;

                // get unrecorded cell
                key[index] = null;
                QuotaCellInfo unrecordedCell = quotaMatrix[key];

                // decrement closed child cells
                unrecordedCell.Counter--;

                // if unrecorded cell still opened, then close it
                if (unrecordedCell.IsOpen == false)
                {
                    unrecordedCell.IsOpen = true;

                    OnCellChanged(quotaMatrix, unrecordedCell);
                }

                // restore key
                key[index] = field;
            }
        }
    }
}