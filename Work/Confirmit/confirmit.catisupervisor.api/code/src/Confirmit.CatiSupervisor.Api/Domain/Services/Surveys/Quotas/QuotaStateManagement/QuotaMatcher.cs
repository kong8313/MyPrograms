using System.Collections.Generic;
using System.Data;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaMatcher
{
    private readonly List<QuotaMatchInfo> _quotas;
    
    public QuotaMatcher()
    {
        _quotas = new List<QuotaMatchInfo>();
    }

    public void AddQuota(List<string> fields,
        List<BvSurveyQuotaCell> quotaCells,
        Dictionary<string, HashSet<string>> availableValues)
    {
        var cellsDict = new Dictionary<string, BvSurveyQuotaCell>();

        foreach (var quotaCellData in quotaCells)
        {
            var cellAnswers = string.Join(";", quotaCellData.Data.FieldValues.Select(x => x.Value));
            cellsDict.Add(cellAnswers, quotaCellData);
        }

        _quotas.Add(new QuotaMatchInfo(fields, cellsDict, availableValues));
    }

    public List<BvInterviewQuotaCell> GetInterviewQuotaCells(DataRow interview)
    {
        var matchedCells = new List<BvInterviewQuotaCell>();

        foreach (var quota in _quotas)
        {
            //any cell as default
            var quotaCell = quota.Cells[string.Join(";", quota.Fields.Select(x => ""))];

            var answerStr = string.Join(";", quota.Fields.Select(x => quota.AvailableValues[x].Contains(interview[x].ToString()) ? interview[x] : ""));
            if (quota.Cells.ContainsKey(answerStr))
            {
                quotaCell = quota.Cells[answerStr];
            }

            var cell = new BvInterviewQuotaCell
            {
                SurveyId = quotaCell.SurveyId,
                QuotaId = quotaCell.QuotaId,
                CellId = quotaCell.CellId,
                InterviewId = (int)interview["respid"]
            };

            matchedCells.Add(cell);
        }

        return matchedCells;
    }

    private class QuotaMatchInfo
    {
        public readonly Dictionary<string, BvSurveyQuotaCell> Cells;
        public readonly List<string> Fields;
        public readonly Dictionary<string, HashSet<string>> AvailableValues;

        public QuotaMatchInfo(List<string> fields,
            Dictionary<string, BvSurveyQuotaCell> cells,
            Dictionary<string, HashSet<string>> availableValues)
        {
            Fields = fields;
            Cells = cells;
            AvailableValues = availableValues;
        }
    }
}