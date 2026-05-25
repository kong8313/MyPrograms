using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Confirmit.SurveyDesign.Model;
using Confirmit.SurveyDesign.Model.Containers;
using Confirmit.SurveyDesign.Model.Extensions;
using Confirmit.SurveyDesign.Model.Forms;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class SurveyQuestionService
{
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;
    private readonly IConfirmitSurveyClient _confirmitSurveyClient;
    private readonly IConfirmitNodesClient _confirmitNodesClient;
    private readonly QuotasQueries _quotasQueries;

    public SurveyQuestionService(ReplicationColumnsQueries replicationColumnsQueries,
        IConfirmitSurveyClient confirmitSurveyClient,
        IConfirmitNodesClient confirmitNodesClient, 
        QuotasQueries quotasQueries)
    {
        _replicationColumnsQueries = replicationColumnsQueries;
        _confirmitSurveyClient = confirmitSurveyClient;
        _confirmitNodesClient = confirmitNodesClient;
        _quotasQueries = quotasQueries;
    }

    public async Task<IEnumerable<SurveyQuestion>> GetSurveyQuestions(BvSurvey survey, bool onlyIntegerQuestions, CancellationToken cancellationToken)
    {
        var replicationColumns = await _replicationColumnsQueries.GetBySurveyId(survey.Sid);
        var questionNames = replicationColumns.Select(x => x.ColumnName);

        return await GetSurveyQuestions(survey.Name, onlyIntegerQuestions, questionNames, cancellationToken);
    }
    
    public async Task<IEnumerable<SurveyQuestion>> GetQuotaQuestions(int companyId, BvSurvey survey, CancellationToken cancellationToken)
    {
        var questionNames = (await _quotasQueries.GetQuotas(companyId, survey.Sid)).SelectMany(q => q.Fields).Distinct();

        return await GetSurveyQuestions(survey.Name, false, questionNames, cancellationToken);
    }

    public async Task<IEnumerable<SurveyQuestion>> GetSurveyQuestions(string projectId, bool onlyIntegerQuestions, IEnumerable<string> questionsNames, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var versions = await _confirmitSurveyClient.GetSurveyVersions(projectId, cancellationToken);
        var launchedVersion = versions.OrderByDescending(x => x.Version).First(x => x.Tag == DocumentVersionTags.Launched).Version;

        var project = await _confirmitSurveyClient.GetSurveyInfo(projectId, cancellationToken);

        var defaultLanguage = project.DefaultLanguage;
        var predefinedLists = await _confirmitNodesClient.GetNodeWithChildren<PredefinedLists>(projectId, WellKnownEntityIds.PredefinedLists, IncludedChildren.All, new[] { NodeType.PredefinedList }, cancellationToken, launchedVersion);

        var result = new List<SurveyQuestion>();
        foreach (var questionName in questionsNames)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var question = await GetQuestionInfo(projectId, questionName, predefinedLists, defaultLanguage, launchedVersion, cancellationToken);
            if (question == null)
                continue;
            if (onlyIntegerQuestions && question.Type != NodeType.Single && question.Type != NodeType.Numeric)
                continue;

            result.Add(question);
        }

        return result;
    }

    private async Task<SurveyQuestion> GetQuestionInfo(string projectId, string questionNme, PredefinedLists predefinedLists, int defaultLanguage, int launchedVersion, CancellationToken cancellationToken)
    {
            // Use 2 parent node type to filter out quotas
            var questionNode = await _confirmitNodesClient.GetNodeByName<QuestionFormBase>(projectId, WellKnownEntityIds.Routing, questionNme,
                null, cancellationToken, launchedVersion, 1);

            if (questionNode == null)
                questionNode = await _confirmitNodesClient.GetNodeByName<QuestionFormBase>(projectId, WellKnownEntityIds.Blocks, questionNme,
                    null, cancellationToken, launchedVersion, 1);

            if (questionNode == null)
                return null;

            var question = new SurveyQuestion()
            {
                Type = GetQuestionType(questionNode),
                Id = questionNode.Name,
                Title = questionNode.FormTexts?.GetValueOrDefault(defaultLanguage)?.Title ??
                        questionNode.FormTexts?.GetValueOrDefault(defaultLanguage)?.Text
            };

            if (questionNode.Type == NodeType.Single)
            {
                var singleNode = (SingleForm)questionNode;
                NodeAnswersHelper.ExpandAnswers(predefinedLists.Nodes, singleNode);

                question.Answers = singleNode.Answers.Select(x => new SurveySingleQuestionAnswer()
                {
                    Code = x.Precode,
                    Text = x.Texts?.GetValueOrDefault(defaultLanguage)?.Text
                });
            }

            return question;
    }
    
    private NodeType GetQuestionType(QuestionFormBase questionNode)
    {
        if (questionNode.Type == NodeType.Open && questionNode is OpenForm openForm)
        {
            if (openForm.Numeric)
                return NodeType.Numeric;
        }

        return questionNode.Type;
    }
}