using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Company : TaggedObjectData
    {
        public string Name { get; set; } = "TestCompany";
        public string Alias { get; set; } = "TestCompanyAlias";
        public bool TelephonyEnabled { get; set; } = true;
        public bool PredictiveDiallingEnabled { get; set; } = true;
        public bool HasFusionInstance { get; set; } = true;
        public int MaxConcurrentInterviewers { get; set; } = 1000;
        public int MaxIvrAgents { get; set; } = 1000;
        public bool Isolated { get; set; } = false;
    }
}

