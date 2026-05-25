using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker
{
    public class RabbitMqConnectionProvider : IRabbitMqConnectionProvider
    {
        private IConnection _connection;
        private readonly string _clientName;

        public RabbitMqConnectionProvider(IConfiguration configuration, IHostApplicationLifetime hostApplicationLifetime)
        {
            // Workaround as suggested here: https://github.com/rabbitmq/rabbitmq-dotnet-client/issues/959
            // Without it concurrent publishing from multiple threads may be slow and even time out because thread pool spawns new threads not fast enough
            // It may not be necessary after updating to RabbitMQ.Client v7 or v8 that will provide fully async api not blocking thread pool threads
            var threads = Environment.ProcessorCount * 32;
            ThreadPool.SetMinThreads(threads, threads);
            
            _clientName = configuration.GetValue<string>("Confirmit:ApplicationName");
            hostApplicationLifetime.ApplicationStopped.Register(CloseConnection);
        }

        public async Task<IConnection> GetConnection()
        {
            if (_connection == null || !_connection.IsOpen)
            {
                CloseConnection();
                _connection = await CreateConnection();
            }

            return _connection;
        }

        private void CloseConnection()
        {
            try
            {
                _connection?.Dispose();
            }
            catch { }
            
            _connection = null;
        }

        private async Task<IConnection> CreateConnection()
        {
            var factory = new ConnectionFactory
            {
                UserName = ConfirmitConfiguration.MessageBrokerUserName,
                Password = ConfirmitConfiguration.MessageBrokerPassword,
                Port = ConfirmitConfiguration.MessageBrokerNodes.First().Port,
            };
            return await factory.CreateConnectionAsync(ConfirmitConfiguration.MessageBrokerNodes.Select(n => n.Host).ToList(), _clientName);
        }
    }
}
