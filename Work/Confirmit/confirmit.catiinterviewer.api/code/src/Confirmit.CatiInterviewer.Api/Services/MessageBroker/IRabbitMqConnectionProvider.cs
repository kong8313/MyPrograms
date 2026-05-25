using System.Threading.Tasks;
using RabbitMQ.Client;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker
{
    public interface IRabbitMqConnectionProvider
    {
        Task<IConnection> GetConnection();
    }
}