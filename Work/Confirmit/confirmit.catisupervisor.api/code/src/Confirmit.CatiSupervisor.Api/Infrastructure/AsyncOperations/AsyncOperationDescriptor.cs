using System;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations
{
    public class AsyncOperationDescriptor
    {
        public AsyncOperationDescriptor(string name, AsyncOperationType operationTypeId, Type operationParametersType)
        {
            Name = name;
            OperationTypeId = operationTypeId;
            OperationParametersType = operationParametersType;
        }

        public string Name { get; }
        public AsyncOperationType OperationTypeId { get; }
        public Type OperationParametersType { get; }
    }
}