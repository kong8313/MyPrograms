namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum DialerErrorCode
    {
        Success = 0,
        NotAvailable = 10,
        NotSupported = 20,
        Restarted = 30,
        InvalidParameter = 40,
        Forbidden = 50,
        Exception = 60,
        UnknownError = 70,
        UnknownAgent = 80,
        WrongAgentState = 90,
        AgentAlreadyLoggedIn = 100,
        UnknownSupervisor = 110,
        UnknownCampaign = 111,
        InvalidDialingMode = 120,
        InvalidExtension = 130,
        InvalidPhoneNumber = 140,
        PhoneNumberAlreadyInUse = 150,
        ResourceAlreadyInUse = 160,
        ResourceNotFound = 170,
        NoMoreLicences = 180,
        NoMoreConferenceResources = 190,
        NoMoreFreeChannels = 200,
        NoMoreSupervisorResources = 210,
        NoMoreVoiceResources = 211,
        WrongStateDialingInProgress = 220,
        WrongStatePaused = 230,
        WrongStateResourceIsBusy = 240,
        WrongStateAgentNotInCall = 245,
        WrongStateNotInConversation = 246,
        WrongState = 247, // Common WrongState code
        AgentIsNotLoggedin = 250,
        AgentAlreadyBeingMonitored = 260,
        MonitoringIsAlreadyStarted = 270
    }
}