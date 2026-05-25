
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker
{
    public interface IRabbitMqMessagePublisher
    {
        Task PublishAll(List<RabbitMqMessage> messages, bool enablePublisherConfirmations);
    }
}