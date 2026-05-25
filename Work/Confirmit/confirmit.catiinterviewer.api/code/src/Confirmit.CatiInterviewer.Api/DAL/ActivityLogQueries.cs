using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class ActivityLogQueries : IActivityLogQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public ActivityLogQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task BulkInsertActivityLogsAsync(List<ActivityLogEntry> entries, CancellationToken cancellationToken)
        {
            if (entries.Count == 0)
            {
                return;
            }
            var table = CreateActivityLogDataTable(entries);

            using (var bulkCopy = new SqlBulkCopy(_sqlConnectionProvider.ConfirmlogConnection))
            {
                bulkCopy.DestinationTableName = "CatiInterviewerActivity";
                bulkCopy.BatchSize = 5000;

                bulkCopy.ColumnMappings.Add("EventTypeId", "EventTypeId");
                bulkCopy.ColumnMappings.Add("EventTypeName", "EventTypeName");
                bulkCopy.ColumnMappings.Add("ServerName", "ServerName");
                bulkCopy.ColumnMappings.Add("CompanyId", "CompanyId");
                bulkCopy.ColumnMappings.Add("SurveyId", "SurveyId");
                bulkCopy.ColumnMappings.Add("ProjectId", "SurveyName");
                bulkCopy.ColumnMappings.Add("InterviewerSid", "InterviewerSid");
                bulkCopy.ColumnMappings.Add("StartTime", "StartTime");
                bulkCopy.ColumnMappings.Add("FinishTime", "FinishTime");
                bulkCopy.ColumnMappings.Add("Duration", "Duration");
                bulkCopy.ColumnMappings.Add("PhoneNumber", "PhoneNumber");
                bulkCopy.ColumnMappings.Add("Details", "Details");
                bulkCopy.ColumnMappings.Add("InterviewId", "InterviewId");

                await bulkCopy.WriteToServerAsync(table, cancellationToken);
            }
        }

        private static DataTable CreateActivityLogDataTable(List<ActivityLogEntry> entries)
        {
            var table = new DataTable();
            table.Columns.Add("EventTypeId", typeof(int));
            table.Columns.Add("EventTypeName", typeof(string));
            table.Columns.Add("ServerName", typeof(string));
            table.Columns.Add("CompanyId", typeof(int));
            table.Columns.Add("SurveyId", typeof(int));
            table.Columns.Add("ProjectId", typeof(string));
            table.Columns.Add("InterviewerSid", typeof(int));
            table.Columns.Add("StartTime", typeof(DateTime));
            table.Columns.Add("FinishTime", typeof(DateTime));
            table.Columns.Add("Duration", typeof(int));
            table.Columns.Add("PhoneNumber", typeof(string));
            table.Columns.Add("Details", typeof(string));
            table.Columns.Add("InterviewId", typeof(int));

            foreach (var entry in entries)
            {
                var row = table.NewRow();
                row["EventTypeId"] = entry.EventTypeId;
                row["EventTypeName"] = entry.EventTypeName ?? string.Empty;
                row["ServerName"] = entry.ServerName ?? string.Empty;
                row["CompanyId"] = entry.CompanyId;
                row["SurveyId"] = entry.SurveyId.HasValue ? (object)entry.SurveyId.Value : DBNull.Value;
                row["ProjectId"] = entry.ProjectId ?? (object)DBNull.Value;
                row["InterviewerSid"] = entry.InterviewerSid;
                row["StartTime"] = entry.StartTime;
                row["FinishTime"] = entry.FinishTime;
                row["Duration"] = entry.Duration;
                row["PhoneNumber"] = entry.PhoneNumber ?? (object)DBNull.Value;
                row["Details"] = entry.Details ?? (object)DBNull.Value;
                row["InterviewId"] = entry.InterviewId.HasValue ? (object)entry.InterviewId.Value : DBNull.Value;
                table.Rows.Add(row);
            }

            return table;
        }
    }
}
