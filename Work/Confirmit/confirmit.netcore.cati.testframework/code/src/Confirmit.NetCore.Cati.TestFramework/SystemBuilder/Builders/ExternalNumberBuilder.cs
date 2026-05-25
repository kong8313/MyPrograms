using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.IntegrationTestFramework;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    class ExternalNumberBuilder : BaseObjectBuilder<ExternalNumber>
    {
        private int ExternalNumberId { get; set; }

        public ExternalNumberBuilder(TestBuilder builder, TestContext context, ExternalNumber data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            CheckAndInitData();

            ExternalNumberId = await Builder.SupervisorApi.InsertExternalTransferTelephoneNumber(Data);

            Context.ExternalNumbers.TryAdd(Data.Tag, new ExternalNumberRef(ExternalNumberId, Data));
        }

        public override async Task SetupAsync()
        {
            if (!string.IsNullOrWhiteSpace(Data.Assigns))
            {
                var assignemnt = Data.Assigns.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                var projectIds = Context.Surveys.Where(survey => assignemnt.Any(x => x == survey.Value.Tag))
                        .Select(x => x.Value.ProjectId).ToArray();

                await Builder.SupervisorApi.AddExternalTelepephoneNumberAssignment(ExternalNumberId, projectIds);
            }
        }

        private void CheckAndInitData()
        {
            if (Data.Phone == null)
            {
                Data.Phone = RandomValue.String;
            }

            if (Data.Description == null)
            {
                Data.Description = $"Description for '{Data.Phone}'";
            }
        }
    }
}
