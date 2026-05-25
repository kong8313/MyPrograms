namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum CallTypes
    {
        Outbound = 0,
        Inbound = 1,
        Transfer = 2
    }

    public enum DialOperationType
    {
        Undefined = 0,
        PlacedInQueue = 1,
        SendToDialer = 2,
        DropBySystemInboundDisabled = 3,
        DropBySystemDdiRecordNotFound = 4,
        DropBySystemInterviewNotFound = 5,
        DropBySystemWrongCallState = 6,
        DropBySchedulingScript = 7,
        DropByRespondent = 8,
        DropBySystemSurveyIsNotOpened = 9,
        DropBySystemSurveyIsNotFound = 10,
        DropBySystemShiftIsNotFound = 11,
        DropBySystemInternalServerError = 12,
        DropBySystemNoAgentsAvailable = 13,
        ConnectedToAgent = 20,

        Skipped = -1
    }

}
