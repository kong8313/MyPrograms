using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Management.Sdk;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.Identity.Sdk.Claims;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.NetCore.TaskSystem.Sdk;
using Confirmit.NetCore.Urn;
using Confirmit.SurveyDesign.Model;
using Confirmit.SurveyDesign.Model.Answers;
using Confirmit.SurveyDesign.Model.Controls;
using Confirmit.SurveyDesign.Model.Forms;
using Confirmit.SurveyDesign.Model.Quotas;
using Confirmit.SurveyDesign.Model.SurveySettings;
using Dapper;
using Xunit;
using Answer = Confirmit.SurveyDesign.Model.Answers.Answer;
using ProcessSampleMode = Confirmit.NetCore.Cati.Management.Sdk.ProcessSampleMode;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class SurveyBuilder : BaseObjectBuilder<Survey>
    {
        private SurveyRef _ref;
        private Refit.Model.Survey _survey;
        public SurveyBuilder(TestBuilder builder, TestContext context, Survey data) : base(builder, context, data)
        {
        }
        public override async Task CreateAsync()
        {
            CheckAndSetupData();

            var testClient = Builder.Scope.GetService<IConfirmitIntegrationTestsClient>();
            var surveyClient = Builder.Scope.GetService<IConfirmitSurveyClient>();
            ProjectInfo projectInfo;

            if (Data.ProjectId == null)
            {
                projectInfo = await testClient.CreateSurveyAsync(Data.Name);

                Data.ProjectId = projectInfo.ProjectId;

                projectInfo.IsCatiSurvey = true;

                switch (Data.DialingMode)
                {
                    case DialingMode.Undefined:
                        projectInfo.DialMode = DialMode.NotSpecified;
                        break;
                    case DialingMode.Manual:
                        projectInfo.DialMode = DialMode.Manual;
                        break;
                    case DialingMode.Preview:
                        projectInfo.DialMode = DialMode.Preview;
                        break;
                    case DialingMode.Automatic:
                        projectInfo.DialMode = DialMode.Automatic;
                        break;
                    case DialingMode.Predictive:
                        projectInfo.DialMode = DialMode.Predictive;
                        break;
                    case DialingMode val:
                        throw new Exception($"Unexpected Survey DialingMode: {val}");
                }

                projectInfo.AllowRespondentsDynamicCreation = Data.IsRespondentsDynamicCreationAllowed;
                projectInfo.UseTypedRespondentData = Data.UseTypedRespondentData;
                projectInfo.SupportTelephoneBlacklist = Data.IsTelephoneBlacklistSupported;
                projectInfo.OneQuestionPerPage = Data.OneQuestionPerPage;

                await surveyClient.PutSurveyInfo(projectInfo.ProjectId, projectInfo, CancellationToken.None);

                if (Data.Questions.Any())
                {
                    await CreateQuestionsForSurvey(projectInfo.ProjectId);
                }

                if (Data.Quotas.Any())
                {
                    await CreateQuotasForSurvey(projectInfo.ProjectId);
                }

                await LaunchProjectWithRetryAsync(projectInfo);
            }
            else
            {
                projectInfo = await surveyClient.GetSurveyInfo(Data.ProjectId, CancellationToken.None);

                if ((int)projectInfo.DialMode != (int)Data.DialingMode)
                {
                    throw new Exception("Surveys shared between tests cannot change dialing mode");
                }
            }

            _survey = await Builder.SupervisorApi.GetSurveyAsync(projectInfo.ProjectId);

            if (Data.Quotas.Any())
            {
                await FillQuotaData(projectInfo.ProjectId, Data.Quotas);
                await UpdateQuotasInCati(projectInfo.ProjectId, Data.Quotas);
            }

            if (!string.IsNullOrEmpty(Data.SearchableFields))
            {
                await FillSearchableFieldsTable(Context.Company.Id, projectInfo.ProjectId, Data.SearchableFields);
            }

            _ref = new SurveyRef(projectInfo.ProjectId, _survey.Id, Data);
            Context.Surveys.TryAdd(Data.Tag, _ref);
        }

        private async Task LaunchProjectWithRetryAsync(ProjectInfo projectInfo)
        {
            const int attempts = 3;
            for (var i = 0; i < attempts; i++)
            {
                try
                {
                    await LaunchProjectAsync(Builder.UserContext.Principal, projectInfo.ProjectId);
                    break;
                }
                catch
                {
                    if (i == attempts - 1)
                    {
                        throw;
                    }
                }
            }
        }

        public override async Task SetupAsync()
        {
            var supervisorApi = Builder.Scope.GetService<ICatiSupervisorClient>();
            int allHoursScheduleId = await GetAllHoursScheduleId(Builder.CompanyId);

            if (Data.Open)
            {
                await supervisorApi.OpenSurveyAsync(_ref.ProjectId);
            }
            else
            {
                await supervisorApi.CloseSurveyAsync(_ref.ProjectId, true);
            }

            if (_survey.InboundCallBehavior != Data.InboundBehavior ||
                Data.SchedulingScript != null && _survey.ScheduleId == allHoursScheduleId ||
                Data.SchedulingScript == null && _survey.ScheduleId != allHoursScheduleId)
            {
                if (Data.SchedulingScript != null)
                    _survey.ScheduleId = Context.SchedulingScripts[Data.SchedulingScript].Id;
                else
                    _survey.ScheduleId = allHoursScheduleId;

                _survey.InboundCallBehavior = Data.InboundBehavior;
                await Builder.SupervisorApi.UpdateSurveyAsync(_ref.ProjectId, _survey);
            }

            await RemoveExistingAssignments(supervisorApi);

            var assignTags = Data.Assigns.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (assignTags.Length != 0)
            {
                var personOrGroupIds = new List<int>();
                foreach (var resourceTag in assignTags)
                {
                    if (Context.Persons.TryGetValue(resourceTag, out var person))
                    {
                        personOrGroupIds.Add(person.Id);
                    }
                    else if (Context.PersonGroups.TryGetValue(resourceTag, out var personGroup))
                    {
                        personOrGroupIds.Add(personGroup.Id);
                    }
                }

                if (personOrGroupIds.Count != 0)
                {
                    await supervisorApi.AddAssignments(_ref.ProjectId, personOrGroupIds);
                }
            }

            var respondentService = Builder.Scope.GetService<RespondentService>();
            await respondentService.DeleteRespondentsInCatiAsync(Builder.CompanyId, _ref.ProjectId, Enumerable.Range(1, 500).ToArray());
            int batchId = await GenerateBatchId();

            foreach (var interview in Data.Interviews)
            {
                var respondentsInfo = new RespondentsInfo
                {
                    Id = 0,
                    Values = new Dictionary<string, object>(),
                    Links = new Dictionary<string, string>()
                };

                respondentsInfo.Values.Add("Email", interview.Email);
                respondentsInfo.Values.Add("RespondentName", interview.RespondentName);
                respondentsInfo.Values.Add("TelephoneNumber", interview.TelephoneNumber);
                respondentsInfo.Values.Add("TimeZoneId", interview.TimeZoneId);
                respondentsInfo.Values.Add("extendedStatus", interview.ITS);
                respondentsInfo.Values.Add("batchId", batchId);

                if (!string.IsNullOrEmpty(interview.Data))
                {
                    var additionalFields = interview.Data.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries))
                        .Select(x => new KeyValuePair<string, object>(x[0], x.Length > 1 ? x[1] : null));

                    foreach (var additionalField in additionalFields)
                    {
                        respondentsInfo.Values.Add(additionalField.Key, additionalField.Value);
                    }
                }

                var respId = await respondentService.AddRespondentAsync(Builder.CompanyId, _ref.ProjectId, interview.ITS, respondentsInfo);
                interview.Id = respId;

                Context.Interviews.TryAdd(interview.Tag, new InterviewRef(_ref, respId, interview));
            }

            if (Data.Interviews.Any())
            {
                var catiClient = Builder.Scope.GetService<CatiManagementClient>();
                await catiClient.UploadSample(Builder.CompanyId, _ref.ProjectId, batchId, ProcessSampleMode.Add,
                    SchedulingMode.Simple, CancellationToken.None);
            }

            foreach (var interview in Data.Interviews)
            {
                if (interview.Call.IsDefined)
                {
                    await UpdateCallData(interview.Id, interview.Call);
                }

                if (interview.ITS != (int)CallOutcome.FreshSample)
                {
                    await UpdateITS(interview.Id, interview.ITS);
                }
            }

            if (Data.ClusteredQuotaName != null)
            {
                _survey.ClusteredQuotaName = Data.ClusteredQuotaName;
                _survey.ClusteredQuotaThreshold = Data.ClusteredQuotaThreshold;

                await Builder.SupervisorApi.UpdateSurveyAsync(_ref.ProjectId, _survey);

                await WaitAsyncOperation(Builder.CompanyId, _survey.Id);
            }
        }

        private async Task RemoveExistingAssignments(ICatiSupervisorClient supervisorApi)
        {
            var response = await supervisorApi.GetAssignments(_ref.ProjectId);

            if (response.IsSuccessStatusCode && response.Content != null && response.Content.Items.Count() > 0)
            {
                var personOrGroupIds = response.Content.Items.ToArray();
                await supervisorApi.RemoveAssignments(_ref.ProjectId, personOrGroupIds.Select(x => x.PersonId).ToList());
            }
        }

        private async Task<int> GenerateBatchId()
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetConfirmConnectInfo()))
            {
                var query = "SELECT NEXT VALUE FOR BatchIdSeq";
                return await connection.QuerySingleAsync<int>(query);
            }
        }

        private async Task UpdateITS(int respId, int its)
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(Builder.CompanyId)))
            {
                var query = @"UPDATE [BvInterview] 
                            SET [TransientState] = @its 
                            WHERE [ID] = @interviewId AND [SurveySID] = @surveyId";
                await connection.ExecuteAsync(query,
                    new
                    {
                        interviewId = respId,
                        surveyId = _survey.Id,
                        its = its
                    });
            }
        }


        private async Task UpdateCallData(int respId, Call call)
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(Builder.CompanyId)))
            {
                var query = @"UPDATE [BvSvySchedule] 
                            SET [Priority] = @priority, [TimeInShift] = @timeInShift, [CallState] = @callState, [Type] = @callType 
                            WHERE [InterviewID] = @interviewId AND [SurveySID] = @surveyId";
                await connection.ExecuteAsync(query,
                    new
                    {
                        priority = call.Priority,
                        timeInShift = call.TimeInShift,
                        callState = call.State,
                        callType = call.Type,
                        interviewId = respId,
                        surveyId = _survey.Id
                    });
            }
        }

        private async Task LaunchProjectAsync(ClaimsPrincipal user, string projectId, bool rebuild = true)
        {
            var _taskSystemClient = Builder.Scope.GetService<IConfirmitTaskSystemClient>();
            var testClient = Builder.Scope.GetService<IConfirmitIntegrationTestsClient>();

            var ti = await _taskSystemClient.RunAdHocTaskAsync(new AdHocTask
            {
                UserName = user.UserName(),
                CompanyId = user.CompanyId(),
                ProjectId = projectId,
                TaskType = 43,
                CreatedByUserId = user.UserName(),
                Parameters = new Dictionary<string, string>
                {
                    {"AssemblyName", "Firmglobal.Confirmit.Tasks"},
                    {"TaskType", "Firmglobal.Confirmit.Tasks.SurveyEngine.LaunchSurvey"},
                    {"GenerateDbOption", rebuild ? "Rebuild" : "CreateNewDatabase"},
                    {"GenerateWiOption", "WiNet"},
                    {"deleteOld", rebuild ? "0" : "1"},
                    {"SuppressDesignLogLogging", "1"}
                }
            });

            await testClient.WaitForTaskCompletion(ti.Id, 300, 2);
        }

        private void CheckAndSetupData()
        {
            if (Data.Name == null)
                Data.Name = $"CATI Test survey Tag={Data.Tag} {DateTime.Now:O}";
        }

        private static SingleForm ConvertFromQuestionToSingleFormQuestion(SingleQuestion question)
        {
            var singleForm = new SingleForm
            {
                Name = question.Name,
                ReplicateDataForMultimode = question.ReplicateDataForMultimode,
                VariableType = question.VariableType
            };
            var answers = new AnswerList();

            var precodesList = question.Precodes.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var precode in precodesList)
            {
                answers.Add(new Answer
                {
                    TextsArray = new[]
                    {
                        new AnswerText
                        {
                            Language = 9,
                            Text = precode
                        }
                    },
                    Precode = precode
                });
            }

            singleForm.Answers = answers;

            return singleForm;
        }
        private async Task CreateQuestionsForSurvey(string projectId)
        {
            var nodesClient = Builder.Scope.GetService<IConfirmitNodesClient>();

            foreach (var question in Data.Questions)
            {
                Node node = question switch
                {
                    SingleQuestion singleQuestion => ConvertFromQuestionToSingleFormQuestion(singleQuestion),
                    NumericQuestion numericQuestion => ConvertFromNumericQuestionToNumericFormQuestion(numericQuestion),
                    OpenTextQuestion textQuestion => ConvertFromOpenTextQuestionToOpenFormQuestion(textQuestion),
                    InternalTransferAction action => ConvertFromInternalTransferActionToTelephony(action),
                    _ => throw new Exception($"Unsupported question type '{question.GetType()}'")
                };

                var createdNode = await nodesClient.CreateNode<Node>(projectId, WellKnownEntityIds.Routing,
                    NodeChildPosition.First, node, CancellationToken.None);

                question.EntityId = createdNode.EntityId;
            }
        }

        private async Task CreateQuotasForSurvey(string projectId)
        {
            var nodesClient = Builder.Scope.GetService<IConfirmitNodesClient>();

            var quotaForms = ConvertFromQuotaDataToQuota(Data.Quotas);
            foreach (var quotaForm in quotaForms)
            {
                await nodesClient.CreateNode(projectId, WellKnownEntityIds.Quotas,
                    NodeChildPosition.First, quotaForm, CancellationToken.None);
            }
        }

        private EntityId GetSingleQuestionEntityId(string questionName)
        {
            return new EntityId(Data.Questions.First(x => x.Name.Equals(questionName, StringComparison.OrdinalIgnoreCase)).EntityId);
        }

        private IEnumerable<Quota> ConvertFromQuotaDataToQuota(
            IEnumerable<QuotaData> quotas)
        {
            var result = new List<Quota> { };

            foreach (var quota in quotas)
            {
                var q = new Quota
                {
                    Name = quota.Name,
                    FormReferencesArray = quota.Fields.Select(x => new FormReference { EntityId = GetSingleQuestionEntityId(x) }).ToArray(),
                    EmailAddress = "q@firmsw.no",
                    IsCatiQuota = true,
                    IsOptimisticQuota = quota.IsOptimistic,
                    QuotaLimits = new List<QuotaLimitSchema>(ConvertFromCellDataToQuotaLimitSchema(quota.Cells))
                };

                result.Add(q);
            }

            return result;
        }

        private IEnumerable<QuotaLimitSchema> ConvertFromCellDataToQuotaLimitSchema(IEnumerable<CellData> quotaCells)
        {
            var result = new List<QuotaLimitSchema>();

            foreach (var cell in quotaCells)
            {
                var l = new QuotaLimitSchema
                {
                    QuotaFields = ConvertFromQuotaLimitValuesToQuotaFieldSchema(cell.Values),
                    Limit = cell.Limit,
                    Priority = cell.Priority,
                    IsDisabled = cell.IsDisabled,
                    QuotaLimitId = -1
                };

                result.Add(l);
            }

            return result;
        }

        private List<QuotaFieldSchema> ConvertFromQuotaLimitValuesToQuotaFieldSchema(string cellValues)
        {
            var result = new List<QuotaFieldSchema>();

            foreach (var field in cellValues.Split(',', ';'))
            {
                var parts = field.Split('=');
                var name = parts[0];
                var value = parts[1] == "" ? null : parts[1];

                var l = new QuotaFieldSchema
                {
                    Value = value,
                    EntityId = GetSingleQuestionEntityId(name)
                };

                result.Add(l);
            }

            return result;
        }

        private static OpenForm ConvertFromOpenTextQuestionToOpenFormQuestion(OpenTextQuestion question)
        {
            return new OpenForm
            {
                Name = question.Name,
                VariableType = question.VariableType,
                ReplicateDataForMultimode = question.ReplicateDataForMultimode,
                FieldWidth = 255
            };
        }
        private static OpenForm ConvertFromNumericQuestionToNumericFormQuestion(NumericQuestion question)
        {
            return new OpenForm
            {
                Name = question.Name,
                VariableType = question.VariableType,
                ReplicateDataForMultimode = question.ReplicateDataForMultimode,
                Numeric = true
            };
        }
        private Telephone ConvertFromInternalTransferActionToTelephony(InternalTransferAction action)
        {
            var groupName = Context.GetGroups(action.TransferResource).Select(group => group.Data.Name).FirstOrDefault();
            return new Telephone
            {
                Name = action.Name,
                TelephoneCommand = new InternalTransferCommand
                {
                    TransferResource = groupName ?? action.TransferResource
                },
                TelephoneCommandType = TelephoneCommandType.InternalTransfer
            };
        }

        private async Task FillQuotaData(string projectId, IEnumerable<QuotaData> quotas)
        {
            var surveyConnectInfo = DbLib.GetSurveyAdminConnectInfo(projectId, DatabaseConstants.DatabaseType.Production);
            using (var connection = SqlConnectionBuilder.GetSqlConnection(surveyConnectInfo))
            {
                foreach (var quota in quotas)
                {
                    var query = $"SELECT [tablename] FROM [{surveyConnectInfo.Schema}].[quotas] WHERE [quotaname] = @quotaName";
                    var quotaTableName = await connection.ExecuteScalarAsync<string>(query, new { quotaName = quota.Name });

                    quota.Id = GetIdFromQuotaTableName(quotaTableName);
                    foreach (var quotaCell in quota.Cells)
                    {
                        query = $"UPDATE [{surveyConnectInfo.Schema}].[{quotaTableName}] SET [counter] = @counter, [balancing_priority] = @priority, [limit] = @limit, [live_limit] = @limit WHERE quotaid = @quotaId";
                        await connection.QueryAsync(query, new
                        {
                            quotaId = quotaCell.Id,
                            counter = quotaCell.Counter,
                            priority = quotaCell.Priority,
                            limit = quotaCell.Limit
                        });
                    }
                }
            }
        }

        private async Task UpdateQuotasInCati(string projectId, QuotaData[] quotas)
        {
            foreach (var quota in quotas)
            {
                if (quota.Cells.Any(quotaCell => quotaCell.Counter > 0))
                {
                    Builder.ManagementService.OnQuotaChanged(projectId, quota.Id);
                    await WaitAsyncOperation(Builder.CompanyId, _survey.Id);
                }
            }
        }

        private int GetIdFromQuotaTableName(string quotaTableName)
        {
            return int.Parse(quotaTableName.Substring("quota_".Length));
        }

        private async Task FillSearchableFieldsTable(int companyId, string projectId, string searchableFields)
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId)))
            {
                var query = "SELECT SID FROM BvSurvey WHERE Name = @ProjectId";
                var surveyId = await connection.ExecuteScalarAsync<int>(query, new { ProjectId = projectId });

                var deleteQuery = "DELETE BvSearchableFields WHERE SurveyId = @SurveyId";
                await connection.ExecuteAsync(deleteQuery, new { SurveyId = surveyId });

                var searchableFieldsList = searchableFields.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var field in searchableFieldsList)
                {
                    query = "SELECT TableID as TableId, ColumnID as ColumnId FROM BvReplicationColumns " +
                            "WHERE TableID IN (SELECT ID FROM BvReplicationTables WHERE SurveySid = @SurveyId) AND ColumnName = @ColumnName";
                    var data = await connection.QueryFirstOrDefaultAsync<ReplicationColumnData>(query,
                        new { SurveyId = surveyId, ColumnName = field });

                    query = "UPDATE [BvSearchableFieldsOrdered] SET [IsEnabled] = 1 WHERE [SurveyId] = @SurveyId AND [FieldName] = @FieldName";
                    await connection.ExecuteAsync(query, new
                    {
                        SurveyId = surveyId,
                        FieldName = field
                    });
                }
            }
        }

        private static async Task WaitAsyncOperation(int companyId, int surveyId)
        {
            var timer = Stopwatch.StartNew();
            int count;
            do
            {
                await Task.Delay(1000);
                count = await GetActiveAsyncOperationsCount(companyId, surveyId);
            } while (timer.Elapsed.TotalSeconds < 30 && count > 0);

            Assert.Equal(0, count);
        }

        private static async Task<int> GetActiveAsyncOperationsCount(int companyId, int surveyId)
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetCatiConnectInfo(companyId)))
            {
                var query = "SELECT COUNT(*) FROM BvAsyncOperationQueue WHERE SurveySid = @SurveyId and State < 2";
                return await connection.ExecuteScalarAsync<int>(query, new { SurveyId = surveyId });
            }
        }

        private async Task<int> GetAllHoursScheduleId(int companyId)
        {
            using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId)))
            {
                var query = "SELECT MIN(ScheduleID) FROM BvSchedule";
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }
    }
}
