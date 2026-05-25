using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Microsoft.Data.SqlClient;
using MultimodeSupervisorService;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class LinkedInterviewProvider
{
    private readonly IDatabaseExpressionService _databaseExpressionService;
    private readonly InterviewersQueries _interviewersQueries;
    private readonly CatiInterviewsQueries _catiInterviewsQueries;
    private readonly SystemSettingsProvider _systemSettingsProvider;
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;
    private readonly SurveysQueries _surveysQueries;
    
    public LinkedInterviewProvider(
        IDatabaseExpressionService databaseExpressionService,
        InterviewersQueries interviewersQueries,
        CatiInterviewsQueries catiInterviewsQueries,
        SystemSettingsProvider systemSettingsProvider,
        ReplicationColumnsQueries replicationColumnsQueries,
        SurveysQueries surveysQueries)
    {
        _databaseExpressionService = databaseExpressionService;
        _interviewersQueries = interviewersQueries;
        _catiInterviewsQueries = catiInterviewsQueries;
        _systemSettingsProvider = systemSettingsProvider;
        _replicationColumnsQueries = replicationColumnsQueries;
        _surveysQueries = surveysQueries;
    }

    public async Task<CatiInterview[]> Find(
        int companyId, int interviewerId, string[] projectIds, string telephoneNumber, string respondentName, string filter)
    {
        var surveys = await _surveysQueries.GetOpenSurveysAssignedOnInterviewer(companyId, interviewerId, projectIds);
        if (surveys.Count == 0)
        {
            return Array.Empty<CatiInterview>();
        }
        
        var parsedFilter = _databaseExpressionService.Parse(filter);
        var parameters = new List<SqlParameter>();
        
        var query = string.IsNullOrEmpty(filter) 
            ? await GenerateQueryWithoutFilter(companyId, interviewerId, telephoneNumber, respondentName, surveys, parameters) 
            : await GenerateQuery(companyId, interviewerId, telephoneNumber, respondentName, parsedFilter, surveys, parameters);

        return await _catiInterviewsQueries.GetCatiInterviews(companyId, query, parsedFilter, parameters.ToArray()); 
    }

    public async Task<CatiInterview[]> GetLinkedInterviews(int companyId, string linkedChain)
    {
        var interviewsList = Array.Empty<CatiInterview>();

        if (!string.IsNullOrWhiteSpace(linkedChain))
        {
            var chain = JsonConvert.DeserializeObject<List<LinkedChainItem>>(linkedChain);

            if (chain != null)
            {
                interviewsList = await _catiInterviewsQueries.GetCatiInterviews(companyId, chain);
            }
        }

        return interviewsList;
    }
    
    private async Task<string> GenerateQueryWithoutFilter(
        int companyId, int interviewerId, string telephoneNumber, string respondentName, 
        List<BvSurvey> surveys, List<SqlParameter> parameters)
    {
        var topCount = Math.Min(100, _systemSettingsProvider.LinkedInterviewsLimit * surveys.Count).ToString();
        var surveyQueryTemplate = await GenerateSurveyQueryTemplate(interviewerId, telephoneNumber, respondentName,
            null, parameters);
            
        var surveyIds = surveys.Select(x => x.Sid);
        parameters.Add(BvIntArrayTypeAdapter.CreateSqlParameter("@SurveyIds", surveyIds));
        return surveyQueryTemplate.Replace("#TopCount#", topCount);
    }
    
    private async Task<string> GenerateQuery(
        int companyId, int interviewerId, string telephoneNumber, string respondentName, 
        List<DatabaseExpression> parsedFilter, List<BvSurvey> surveys, List<SqlParameter> parameters)
    {
        var topCount = _systemSettingsProvider.LinkedInterviewsLimit.ToString();
        var surveyQueryTemplate = await GenerateSurveyQueryTemplate(interviewerId, telephoneNumber, respondentName,
            parsedFilter, parameters);

        var surveySpecificQueries = await Task.WhenAll(surveys.Select(async survey =>
            {
                var (whereClause, filterColumns) =
                    await GenerateFilterColumnsAndWhereClause(companyId, survey, parsedFilter);
                return (surveyQueryTemplate + whereClause)
                    .Replace("#TopCount#", topCount)
                    .Replace("#FilterColumns#", filterColumns)
                    .Replace("#SurveyId#", survey.Sid.ToString())
                    .Replace("#ProjectId#", survey.Name)
                    .Replace("#DestinationTableName#", survey.DestinationTableName);
            }
        ));
        return string.Join("\r\nUNION ALL\r\n", surveySpecificQueries);
    }

    private async Task<(string, string)> GenerateFilterColumnsAndWhereClause(int companyId, BvSurvey survey, List<DatabaseExpression> parsedFilter)
    {
        var whereClause = new StringBuilder();
        var columns = new List<string>();
        var filterColumns = string.Empty;

        int paramIndex = 0;
        foreach (var expression in parsedFilter)
        {
            var parameterName = "@P" + (++paramIndex);
            if (await _replicationColumnsQueries.DoesColumnExist(companyId, survey.Sid, expression.ColumnName))
            {
                whereClause.AppendFormat(" AND r.{0} = {1}", expression.EscapedSqlColumnName, parameterName);
                columns.Add(expression.EscapedSqlColumnName);
            }
            else
            {
                columns.Add("NULL AS " + expression.EscapedSqlColumnName);
            }
        }
        if (columns.Count > 0)
        {
            filterColumns = "," + string.Join(",", columns);
        }

        return (whereClause.ToString(), filterColumns);
    }

    private async Task<string> GenerateSurveyQueryTemplate(
        int interviewerId, string telephoneNumber, string respondentName,
        List<DatabaseExpression> filter, List<SqlParameter> parameters)
    {
        var checkAssignmentsJoin = string.Empty;
        var whereClause = new StringBuilder();

        if (!string.IsNullOrEmpty(telephoneNumber))
        {
            whereClause.AppendFormat(" AND i.TelephoneNumber LIKE( @telephoneNumber )");
            parameters.Add(new SqlParameter("@telephoneNumber", telephoneNumber + "%"));
        }

        if (!string.IsNullOrEmpty(respondentName))
        {
            whereClause.AppendFormat(" AND i.RespondentName LIKE( @respondentName )");
            parameters.Add(new SqlParameter("@respondentName", respondentName + "%"));
        }

        var personAssignmentListMode =
            (PersonAssignmentListMode)(await _interviewersQueries.GetByIdAsync(interviewerId)).AssignmentsListMode;
        if (personAssignmentListMode == PersonAssignmentListMode.AssignedCallsOnly)
        {
            checkAssignmentsJoin =
                "INNER JOIN BvPersonRel p ON p.ObjectSID = c.ExplicitSID and p.PersonSID = @PersonSID";
            parameters.Add(new SqlParameter("@PersonSID", interviewerId));
        }

        if (filter == null || !filter.Any())
        {
            return $@"SELECT TOP(#TopCount#) s.Name as ProjectId, i.ID as InterviewId, i.TelephoneNumber, i.RespondentName
                        FROM BvSvySchedule c 
                        INNER JOIN BvInterview i ON c.SurveySID = i.SurveySID AND c.InterviewId = i.ID
                        INNER JOIN BvSurvey s ON s.SID = c.SurveySID  
                        {checkAssignmentsJoin}
                        INNER JOIN @SurveyIds a ON i.SurveySID = a.Value
                        WHERE  c.CallState <> 0{whereClause}";
        }

        int paramIndex = 0;
        foreach (var expression in filter)
        {
            var parameterName = "@P" + (++paramIndex);
            parameters.Add(new SqlParameter(parameterName, expression.Value));
        }

        return
            $@"SELECT TOP(#TopCount#) '#ProjectId#' as ProjectId, i.ID as InterviewId, i.TelephoneNumber, i.RespondentName #FilterColumns#
                FROM BvSvySchedule c 
                INNER JOIN BvInterview i ON c.SurveySID = i.SurveySID AND c.InterviewId = i.ID
                {(paramIndex > 0 ? "INNER JOIN #DestinationTableName# as r ON i.ID = r.respid \r\n" : " \r\n")}
                {checkAssignmentsJoin}
                WHERE c.CallState <> 0 AND i.SurveySID = #SurveyId#{whereClause}";
    }
}