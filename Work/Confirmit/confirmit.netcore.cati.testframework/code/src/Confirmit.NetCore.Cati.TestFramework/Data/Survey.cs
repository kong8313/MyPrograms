using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Survey : TaggedObjectData
    {
        private readonly SharedSurvey _sharedSurvey;

        public Survey()
        {
            _sharedSurvey = new SharedSurvey();
        }

        public Survey(SharedSurvey sharedSurvey)
        {
            DialingMode = sharedSurvey.DialingMode;
            IsRespondentsDynamicCreationAllowed = sharedSurvey.IsRespondentsDynamicCreationAllowed;
            OneQuestionPerPage = sharedSurvey.OneQuestionPerPage;
            UseTypedRespondentData = sharedSurvey.UseTypedRespondentData;
            Questions = sharedSurvey.Questions;
            Quotas = sharedSurvey.Quotas;

            _sharedSurvey = sharedSurvey;
        }

        public Interview[] Interviews { get; set; } = { };

        public string Assigns { get; set; } = "";

        public bool Open { get; set; } = true;

        public DialingMode DialingMode { get; set; } = DialingMode.Preview;

        public string Name
        {
            get => _sharedSurvey.Name;
            set => _sharedSurvey.Name = value;
        }

        public Language[] Languages { get; set; } = { };

        public bool AutoStartRecording { get; set; }

        public bool IsRespondentsDynamicCreationAllowed { get; set; }

        public bool OneQuestionPerPage { get; set; }
        
        public Question[] Questions { get; set; } = { };

        public QuotaData[] Quotas = { };

        public string ClusteredQuotaName { get; set; }

        public int ClusteredQuotaThreshold { get; set; }

        public string SearchableFields { get; set; } = "";

        public bool UseTypedRespondentData { get; set; }

        public string ProjectId
        {
            get => _sharedSurvey.ProjectId;
            set => _sharedSurvey.ProjectId = value;
        }

        public bool IsWholeInterviewRecordingEnabled { get; set; }

        public InboundSurveyBehavior InboundBehavior { get; set; } = InboundSurveyBehavior.MatchOnly;

        public string SchedulingScript { get; set; }

        public bool IsAddingRespondentsSuccessfulInRespondentsService { get; set; } = true;

        public bool IsTelephoneBlacklistSupported { get; set; } = false;

        public QuotaData GetQuota(string quotaName)
        {
            return Quotas.Single(x => x.Name == quotaName);
        }
    }
}