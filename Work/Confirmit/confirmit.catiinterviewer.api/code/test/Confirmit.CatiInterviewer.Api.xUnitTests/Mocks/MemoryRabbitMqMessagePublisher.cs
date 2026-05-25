using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryRabbitMqMessagePublisher : IRabbitMqMessagePublisher
    {
        public List<RabbitMqMessage> PublishedMessages = new List<RabbitMqMessage>();
        public Action CustomPublish { get; set; }
        public async Task PublishAll(List<RabbitMqMessage> messages, bool enablePublisherConfirmations)
        {
            if (CustomPublish != null)
            {
                CustomPublish();
            }
            else
            {
                PublishedMessages.AddRange(messages);
            }
        }
    }
}
