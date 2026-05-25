using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Confirmit.CatiInterviewer.Api.Services;

public class RespondentVariablesService
{
    private readonly IConfigurationService _configurationService;
    private readonly SurveyMetadataService _surveyMetadataService;
    private readonly IRespondentQueries _respondentQueries;
    private readonly ILogger<RespondentVariablesService> _logger;

    public RespondentVariablesService(IConfigurationService configurationService, SurveyMetadataService surveyMetadataService, IRespondentQueries respondentQueries, ILogger<RespondentVariablesService> logger)
    {
        _configurationService = configurationService;
        _surveyMetadataService = surveyMetadataService;
        _respondentQueries = respondentQueries;
        _logger = logger;
    }

    public async Task<Dictionary<string, object>> GetVariablesToSendToDialer(int companyId, string projectId, int interviewId)
    {
        try
        {
            var variablesStr = _configurationService.GetSetting("Dialer.RespondentVariablesToSend", companyId, "");
            if (variablesStr == "")
                return null;

            var columnNames = await _surveyMetadataService.GetRespondentColumnNames(projectId);

            var existingVariables = variablesStr.Split(',').Select(x => x.Trim()).Where(x => columnNames.Contains(x, StringComparer.OrdinalIgnoreCase)).ToList();

            if (!existingVariables.Any())
                return null;


            return await _respondentQueries.GetRespondentVariables(projectId, interviewId, existingVariables);
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, "Error while fetching respondent variables");
            return null;
        }
    }
}