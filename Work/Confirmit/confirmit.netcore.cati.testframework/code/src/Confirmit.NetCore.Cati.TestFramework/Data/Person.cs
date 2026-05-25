using System;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Person : TaggedObjectData
    {
        public string Name;
        public string Password = "PWD!";
        public string DisplayName = "";
        public TaskChoiceMode TaskChoice = TaskChoiceMode.Automatic;
        public string CallCenter = Data.CallCenter.Default.Tag;
        public DialType DialType = DialType.Automatic;
        public bool Locked = false;
        public string MemberOfGroups = "";
        public int FailedLoginAttempts = 0;
        public DateTime PwdSetDate = DateTime.UtcNow;
        public AgentType AgentType = AgentType.LiveAgent;
        public TaskChoicePermissions TaskChoicePermissions = 0;
        public string AutomaticSurvey = "";
        public AssignmentListMode AssignmentsListMode = AssignmentListMode.AllCalls;
        public bool IsSSOEnabled = false;
    }
}