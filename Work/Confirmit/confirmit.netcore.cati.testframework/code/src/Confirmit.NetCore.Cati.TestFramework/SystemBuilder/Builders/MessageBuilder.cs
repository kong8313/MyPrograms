using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.IntegrationTestFramework;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class MessageBuilder : BaseObjectBuilder<Message>
    {
        public MessageBuilder(TestBuilder builder, TestContext context, Message data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            CheckAndInitData();

            Context.Messages.TryAdd(Data.Tag, new MessageRef(Data.Id, Data));
        }

        public override async Task SetupAsync()
        {
            if (!string.IsNullOrWhiteSpace(Data.Assigns))
            {
                var assignemnt = Data.Assigns.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                var personsIds = Context.Persons.Where(person => assignemnt.Any(x => x == person.Value.Tag))
                        .Select(x => x.Value.Id).ToArray();

                await Builder.SupervisorService.SendMessageToInterviewersAsync(personsIds, false, Data.Body, Data.SupervisorName);
            }
        }

        private void CheckAndInitData()
        {
            if (string.IsNullOrEmpty(Data.Body))
            {
                Data.Body = RandomValue.String;
            }

            if (string.IsNullOrEmpty(Data.SupervisorName))
            {
                Data.SupervisorName = "Supervisor";
            }
        }
    }
}
