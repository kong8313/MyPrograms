using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.IntegrationTestFramework;
using SupervisorServiceTestFramework;
using AgentType = SupervisorServiceTestFramework.AgentType;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class PersonBuilder : BaseObjectBuilder<Person>
    {
        public PersonBuilder(TestBuilder builder, TestContext context, Person data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            CheckAndInitData();

            await Builder.SupervisorService.CreateOrUpdatePersonAsync(
                Context.CallCenter[Data.CallCenter].Id,
                0,
                Data.Name,
                "",
                Data.DisplayName,
                Data.Password,
                ConvertTaskChoice(Data.TaskChoice),
                ConvertAssignmentListMode(Data.AssignmentsListMode),
                ConvertTaskChoicePermissions(Data.TaskChoicePermissions),
                new int[] { 14 },
                null,
                0,
                null,
                (SupervisorServiceTestFramework.DialType)Data.DialType,
                Data.AgentType == Framework.Common.AgentType.LiveAgent ? AgentType.LiveAgent : AgentType.IvrAgent,
                Data.IsSSOEnabled,
                null);

            var interviewer = await Builder.SupervisorApi.GetInterviewersAsync(Data.Name);

            Context.Persons.TryAdd(Data.Tag, new PersonRef(interviewer.Single().Id, Data));
        }

        private void CheckAndInitData()
        {
            if (Data.Name == null)
                Data.Name = RandomValue.String;
        }

        private AgentTaskChoiceMode ConvertTaskChoice(TaskChoiceMode mode)
        {
            switch (mode)
            {
                case TaskChoiceMode.Automatic:
                    return AgentTaskChoiceMode.Automatic;
                case TaskChoiceMode.SurveyAssignment:
                    return AgentTaskChoiceMode.CampaignAssignment;
                case TaskChoiceMode.Manual:
                    return AgentTaskChoiceMode.Manual;
                case TaskChoiceMode.Choice:
                    return AgentTaskChoiceMode.Choice;
                default:
                    throw new Exception($"TaskChoiceMode '{mode}' doesn't supported.");
            }
        }

        private SupervisorServiceTestFramework.TaskChoicePermissions ConvertTaskChoicePermissions(Confirmit.NetCore.Cati.Framework.Common.TaskChoicePermissions permissions)
        {
            return (SupervisorServiceTestFramework.TaskChoicePermissions)(int)permissions;
        }

        private PersonAssignmentListMode ConvertAssignmentListMode(AssignmentListMode assignmentListMode)
        {
            return (PersonAssignmentListMode)(int)assignmentListMode;
        }

        public override async Task SetupAsync()
        {
            int[] groups = new int[0];

            if (Data.MemberOfGroups != null)
            {
                var groupTags = Data.MemberOfGroups.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                groups = Context.GetGroups(groupTags).Select(group => group.Id).ToArray();
            }

            await Builder.SupervisorApi.SetPersonParentGroup(Context.Persons[Data.Tag].Id, groups);
        }
    }
}
