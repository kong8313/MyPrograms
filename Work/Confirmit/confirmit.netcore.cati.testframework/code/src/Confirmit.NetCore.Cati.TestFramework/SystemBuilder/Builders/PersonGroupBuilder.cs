using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.IntegrationTestFramework;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class PersonGroupBuilder : BaseObjectBuilder<PersonGroup>
    {
        public PersonGroupBuilder(TestBuilder builder, TestContext context, PersonGroup data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            CheckAndInitData();

            var model = new Refit.Model.PersonGroup()
            {
                Name = Data.Name,
                Description = Data.Description,
                TransferBehavior = (byte)Data.TransferBehavior,
                InboundBehavior = (byte)Data.InboundBehavior
            };

            var groups = await Builder.SupervisorApi.GetAllPersonGroups();

            var id = groups.SingleOrDefault(x => x.Name == Data.Name)?.Id ?? 0;
            if (id == 0)
            {
                id = await Builder.SupervisorApi.AddPersonGroup(model);
            }
            else
            {
                await Builder.SupervisorApi.UpdatePersonGroup(id, model);
            }

            Context.PersonGroups.TryAdd(Data.Tag, new PersonGroupRef(id, Data));
        }

        private void CheckAndInitData()
        {
            if (Data.Name == null)
            {
                Data.Name = $"CATI Test person group Tag={Data.Tag}";
            }

            Data.Name += RandomValue.String;
        }
    }
}
