using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Dialer : TaggedObjectData
    {
        public int Id = 1;
        public string Name;
        public DialType DialType = DialType.Automatic;
        public DialerConfigurationType DialerConfigurationType = DialerConfigurationType.Simulator;
        public bool IsConnected = true;
        public bool IsActive = true;
        public bool IsReloginNeededOnCampaignChange = true;
        public bool IsHangUpSupported = true;
        public bool IsPauseOrResumePlaybackSupported = true;
        public bool IsToggleAgentListensToPlaybackOrRespondentSupported = true;
        public bool IsDynamicExtensionNumberAllowedForLocalAgents = true;
        public bool IsDynamicExtensionNumberAllowedForRemoteAgents = true;
        public string SupportedPersonModes = "Automatic,Manual,CampaignAssignment";
        public DdiNumber[] DdiNumbers = null;
    }

    public class DdiNumber
    {
        public string Survey;
        public string Number;
    }

    public class PredictiveDialer : Dialer
    {
        public PredictiveDialer()
        {
            Id = 1;
            Name = "PredictiveDialer";
            DialType = DialType.Automatic;
        }
    }

    public class ManualDialer : Dialer
    {
        public ManualDialer()
        {
            Id = 2;
            Name = "ManualDialer";
            DialType = DialType.Manual;
        }
    }

    public class AssistedDialer : Dialer
    {
        public AssistedDialer()
        {
            Id = 3;
            Name = "AssistedDialer";
            DialType = DialType.Assisted;
        }
    }
}
