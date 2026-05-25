using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Cati.TestFramework;
using Refit;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    public static class ConsolesExtensions
    {
        private static JsonSerializerOptions ConsoleDataOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                new OperationDataJsonConverter(),
                new SubOperationDataJsonConverter()
            }
        };

        public static async Task<ConsoleData> GetParsedStateAsync(this IInterviewerApi interviewerApi)
        {
            return await GetStateInternalAsync<ConsoleData>(interviewerApi);
        }

        public static async Task<TypedConsoleData<T>> GetParsedStateAsync<T>(this IInterviewerApi interviewerApi) where T : OperationData
        {
            return await GetStateInternalAsync<TypedConsoleData<T>>(interviewerApi);
        }

        private static async Task<T> GetStateInternalAsync<T>(IInterviewerApi interviewerApi)
        {
            var response = await interviewerApi.GetStateAsync();

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return default;

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(content, ConsoleDataOptions);
        }

        public static async Task ExecuteCommandAsync(this IInterviewerApi interviewerApi, CommandData command, object body)
        {
            await interviewerApi.PutCommandAsync(command.Name, command.ETag, body);
        }

        public static bool DefaultStatePredicate(ConsoleData state)
        {
            return state == null || state.Operation.Type != OperationType.Waiting;
        }

        public static async Task<IInterviewerApi> WaitAsync(this IInterviewerApi interviewerApi, Func<ConsoleData, bool> predicate = null, string predicateDescription = "interactive or logged out")
        {
            predicate = predicate ?? DefaultStatePredicate;

            var timeoutSeconds = 60;
            var deadline = DateTime.UtcNow.Add(TimeSpan.FromSeconds(timeoutSeconds));

            var state = await interviewerApi.GetParsedStateAsync();

            while (!predicate(state))
            {
                if (DateTime.UtcNow >= deadline)
                {
                    throw new Exception($"Console did not reach expected state ({predicateDescription}) within ({timeoutSeconds} seconds). Last state:{Environment.NewLine + JsonSerializer.Serialize(state)}");
                }

                await Task.Delay(TimeSpan.FromMilliseconds(200));

                state = await interviewerApi.GetParsedStateAsync();
            }

            return interviewerApi;
        }

        public static async Task<IInterviewerApi> WaitAsync(this IInterviewerApi interviewerApi, OperationType operationType)
        {
            return await WaitAsync(interviewerApi, x => x?.Operation?.Type == operationType, operationType.ToString());
        }

        public static async Task<TypedConsoleData<InterviewingOperationData>> WaitInterviewingStateAsync(this IInterviewerApi interviewerApi, InterviewRef interview = null)
        {
            var api = await interviewerApi.WaitAsync(OperationType.Interviewing);
            var state = await api.GetParsedStateAsync<InterviewingOperationData>();
            state.AssertStartedInterview(interview);

            return state;
        }

        public static async Task<TOperation> WaitInterviewingOperationAsync<TOperation>(this IInterviewerApi interviewerApi, Func<TOperation, bool> predicate = null)
            where TOperation : SubOperationData
        {
            var api = await WaitAsync(interviewerApi, state =>
                {
                    if (state.Operation is InterviewingOperationData interviewing)
                    {
                        if (interviewing.Operation is TOperation operation)
                        {
                            return predicate == null || predicate(operation);
                        }
                    }

                    return false;
                });
            var state = await api.GetParsedStateAsync<InterviewingOperationData>();
            return state.Operation.Operation as TOperation;
        }

        public static async Task<SubOperationData> WaitInterviewSubOperationStateAsync(this IInterviewerApi interviewerApi, Func<SubOperationData, bool> predicate)
        {
            var api = await interviewerApi.WaitAsync(x => x.Operation is InterviewingOperationData operation && predicate(operation.Operation));
            var state = await api.GetParsedStateAsync<InterviewingOperationData>();

            return state.Operation.Operation;
        }

        public static async Task<TypedConsoleData<ConfiguringTelephonyOperationData>> WaitConfiguringTelephonyStateAsync(this IInterviewerApi interviewerApi, InterviewRef interview = null)
        {
            var api = await interviewerApi.WaitAsync(OperationType.ConfiguringTelephony);
            return await api.GetParsedStateAsync<ConfiguringTelephonyOperationData>();
        }

        public static async Task<TypedConsoleData<BreakOperationData>> WaitBreakStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.Break);
            return await api.GetParsedStateAsync<BreakOperationData>();
        }

        public static async Task<TypedConsoleData<NoCallsOperationData>> WaitNoCallsStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.NoCalls);
            return await api.GetParsedStateAsync<NoCallsOperationData>();
        }

        public static async Task<TypedConsoleData<SimpleOperationData>> WaitSelectingTaskChoiceStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.SelectingTaskChoice);
            return await api.GetParsedStateAsync<SimpleOperationData>();
        }
        
        public static async Task<TypedConsoleData<SimpleOperationData>> WaitSelectingDialTypeStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.SelectingDialType);
            return await api.GetParsedStateAsync<SimpleOperationData>();
        }
        
        public static async Task<TypedConsoleData<SimpleOperationData>> WaitSelectingSurveyStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.SelectingSurvey);
            return await api.GetParsedStateAsync<SimpleOperationData>();
        }

        public static async Task<TypedConsoleData<SimpleOperationData>> WaitSelectingInterviewStateAsync(this IInterviewerApi interviewerApi)
        {
            var api = await interviewerApi.WaitAsync(OperationType.SelectingInterview);
            return await api.GetParsedStateAsync<SimpleOperationData>();
        }

        public static async Task WaitLoggedOutStateAsync(this IInterviewerApi interviewerApi)
        {
            await interviewerApi.WaitAsync(x => x == null, "logged out");
        }

        public static CommandsExecutor Commands(this IInterviewerApi interviewerApi)
        {
            return new CommandsExecutor(interviewerApi);
        }

        public static async Task<ConsoleData> GetParsedStateAsync(this Task<IInterviewerApi> apiTask)
        {
            var api = await apiTask;
            return await api.GetParsedStateAsync();
        }

        public static async Task<TypedConsoleData<T>> GetParsedStateAsync<T>(this Task<IInterviewerApi> apiTask) where T : OperationData
        {
            var api = await apiTask;
            return await api.GetParsedStateAsync<T>();
        }

        public static async Task<HttpResponseMessage> GetStateAsync(this Task<IInterviewerApi> apiTask)
        {
            var api = await apiTask;
            return await api.GetStateAsync();
        }

        public static async Task<HttpResponseMessage> DeleteIntentsLogoutAsync(this Task<IInterviewerApi> apiTask)
        {
            var api = await apiTask;
            return await api.DeleteIntentsLogoutAsync();
        }

        public static async Task<ApiResponse<IEnumerable<SurveysListItem>>> GetSurveysListAsync(this Task<IInterviewerApi> apiTask)
        {
            var api = await apiTask;
            return await api.GetSurveysListAsync();
        }

        public static async Task<ApiResponse<InterviewList>> GetSurveyInterviewsAsync(this Task<IInterviewerApi> apiTask, string projectId, Dictionary<string, string> parameters)
        {
            var api = await apiTask;
            return await api.GetSurveyInterviewsAsync(projectId, parameters);
        }
    }

    public class TypedConsoleData<TOperationData> : ConsoleData where TOperationData : OperationData
    {
        [JsonIgnore]
        public new TOperationData Operation => (TOperationData)base.Operation;
    }
}