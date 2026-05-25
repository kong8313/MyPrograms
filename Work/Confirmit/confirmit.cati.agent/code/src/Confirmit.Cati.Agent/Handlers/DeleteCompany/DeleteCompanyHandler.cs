using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.Cati.Agent.Handlers.DeleteCompany
{
    internal class DeleteCompanyHandler(IDeleteCompanyWorker worker, IServiceProvider serviceProvider) : IWorkOn<DeleteCompanyMessage>
    {
        public async Task Execute(DeleteCompanyMessage message, CancellationToken cancellationToken)
        {
            var context = serviceProvider.GetService<IConfirmitContextAccessor>();
            context.ServiceProvider = serviceProvider;
            
            await worker.Execute(message);
        }
    }
}