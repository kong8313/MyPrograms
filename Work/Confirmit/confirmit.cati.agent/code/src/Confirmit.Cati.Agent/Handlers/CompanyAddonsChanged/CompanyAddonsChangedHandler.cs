using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged
{
    internal class CompanyAddonsChangedHandler(ICompanyAddonsChangedWorker worker, IServiceProvider serviceProvider) : IWorkOn<CompanyAddonsChangedMessage>
    {
        public async Task Execute(CompanyAddonsChangedMessage message, CancellationToken cancellationToken)
        {
            var context = serviceProvider.GetService<IConfirmitContextAccessor>();
            context.ServiceProvider = serviceProvider;
            
            await worker.Execute(message);
        }
    }
}