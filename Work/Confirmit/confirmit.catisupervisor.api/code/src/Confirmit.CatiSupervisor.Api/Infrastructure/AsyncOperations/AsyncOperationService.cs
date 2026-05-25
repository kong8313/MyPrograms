using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using ManagementMultimodeInstance;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations
{
    public class AsyncOperationService
    {
        private readonly AsyncOperationFactory _asyncOperationFactory;
        private readonly AsyncOperationQueries _asyncOperationQueries;

        public AsyncOperationService(AsyncOperationFactory asyncOperationFactory, AsyncOperationQueries asyncOperationQueries)
        {
            _asyncOperationFactory = asyncOperationFactory;
            _asyncOperationQueries = asyncOperationQueries;
        }

        /// <summary>
        /// Adds new async operation to the queue
        /// </summary>
        /// <param name="title">Human-readable text describing the operation</param>
        /// <param name="isInitiatedBySystem">Flag indicating whether the operation is initiated by system or by supervisor</param>
        /// <param name="parameters">Operation parameters</param>
        /// <param name="priority">Operation priority</param>
        /// <param name="supervisorName">Username of supervisor who initiated the operation</param>
        /// <param name="callCenterId">Call center ID to link operation to. 0 indicates that operation is not linked to a specific call center</param>
        /// <returns></returns>
        public async Task<BvAsyncOperationQueue> Enqueue(
            string title,
            bool isInitiatedBySystem, 
            IAsyncOperationParameters parameters, 
            AsyncOperationPriority priority,
            string supervisorName,
            int callCenterId = 0)
        {
            var serializedOperationParameters = SerializeParameters(parameters);

            var type = _asyncOperationFactory.GetOperationTypeByParametersType(parameters.GetType());

            var entity = new BvAsyncOperationQueue
            {
                CallCenterId = callCenterId,
                Title = title,
                IsInitiatedBySystem = isInitiatedBySystem,
                Type = (byte)type,
                Parameters = serializedOperationParameters,
                SurveySid = parameters.SurveyId,
                Priority = (int) priority,
                CreatedBySupervisorName = supervisorName,
                QueuedDate = DateTime.UtcNow,
                State = (byte) AsyncOperationState.Queued,
                Server = ""
            };

            await _asyncOperationQueries.InsertAsyncOperation(entity);

            return entity;
        }

        public async Task<BvAsyncOperationQueue> GetAsyncOperation(int operationId)
        {
            var operation = await _asyncOperationQueries.GetById(operationId);
            return operation;
        }

        private static string SerializeParameters(IAsyncOperationParameters parameters)
        {
            var serializer = new XmlSerializer(parameters.GetType());
            using (var stringWriter = new StringWriter())
            {
                serializer.Serialize(stringWriter, parameters);

                return stringWriter.ToString();
            }
        }
    }
}