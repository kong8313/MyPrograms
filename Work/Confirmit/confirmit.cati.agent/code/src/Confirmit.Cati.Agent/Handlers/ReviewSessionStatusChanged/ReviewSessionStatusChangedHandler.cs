using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged
{
    internal class ReviewSessionStatusChangedHandler(IReviewSessionStatusChangedWorker worker, IServiceProvider serviceProvider) : IWorkOn<ReviewSessionStatusChangedMessage>
    {
        public async Task Execute(ReviewSessionStatusChangedMessage message, CancellationToken cancellationToken)
        {
            var context = serviceProvider.GetService<IConfirmitContextAccessor>();
            context.ServiceProvider = serviceProvider;
            
            await worker.Execute(message);
        }
    }
}