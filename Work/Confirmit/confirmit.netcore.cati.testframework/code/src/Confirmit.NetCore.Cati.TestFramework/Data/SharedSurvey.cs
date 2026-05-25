using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class SharedSurvey
    {
        public string ProjectId { get; set; }

        public DialingMode DialingMode { get; set; } = DialingMode.Preview;
        public bool IsRespondentsDynamicCreationAllowed { get; set; }
        public bool UseTypedRespondentData { get; set; }
        public Question[] Questions { get; set; } = { };
        public QuotaData[] Quotas { get; set; } = { };
        public string Name { get; set; }
        public bool OneQuestionPerPage { get; set; }
    }
}