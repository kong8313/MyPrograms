using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class CallCenterBuilder : BaseObjectBuilder<CallCenter>
    {
        public CallCenterBuilder(TestBuilder builder, TestContext context, CallCenter data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            CheckAndInitData();

            int callCenterId = 1;

            if (Data.Tag != CallCenter.Default.Tag)
            {
                var supervisorApiClient = Builder.Scope.GetService<ICatiSupervisorClient>();
                var callCenter = await supervisorApiClient.CreateCallCenter(new NewCallCenterModel() {
                    Name = Data.Name,
                    Description = "test call center",
                    DialerId = 0,
                    HidePii = false,
                    LocalTimezoneId = 1
                });
                callCenterId = callCenter.Id;
            }

            Context.CallCenter.TryAdd(Data.Tag, new CallCenterRef(callCenterId, Data));
        }

        private void CheckAndInitData()
        {
            if (Data.Dialer != CallCenter.Default.Dialer)
                throw new Exception("Custom dialer configuration doesn't supported");
        }
    }
}