using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class MessageBrokerHeartbeatService : IHostedService
    {
        public static readonly TimeSpan HeartbeatInterval = TimeSpan.FromSeconds(60);
        private readonly IMessageBrokerService _messageBrokerService;
        private Timer _timer;

        public MessageBrokerHeartbeatService(IMessageBrokerService messageBrokerService)
        {
            _messageBrokerService = messageBrokerService;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(
                SendHeartbeat,
                null,
                TimeSpan.Zero,
                HeartbeatInterval
            );

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Dispose();

            return Task.CompletedTask;
        }

        private void SendHeartbeat(object state)
        {
            _messageBrokerService.SendHeartbeatNotification();
        }
    }
}
