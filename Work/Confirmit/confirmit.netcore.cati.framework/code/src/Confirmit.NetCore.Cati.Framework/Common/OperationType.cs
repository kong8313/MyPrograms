using System.Runtime.Serialization;

namespace Confirmit.NetCore.Cati.Framework.Common
{
    [DataContract(Namespace = "http://www.confirmit.com/ManagementService/08/06/2009/OperationType")]
    public enum OperationType : byte
    {
        [EnumMember]
        Undefined = 0,
        [EnumMember]
        Interview = 1,
        [EnumMember]
        WebInterview = 2,
        [EnumMember]
        AddRecordInWebInterview = 3,
        [EnumMember]
        UpdateRecordInWebInterview = 4,
        [EnumMember]
        SampleAddFullScheduling = 5,
        [EnumMember]
        SimpleAddSchedulingSample = 6,
        [EnumMember]
        EnableCalls = 7,
        [EnumMember]
        DisableCalls = 8,
        [EnumMember]
        DeleteCallsByFcd = 9,
        [EnumMember]
        DeleteCalls = 10,
        [EnumMember]
        DisableByFcd = 11,
        [EnumMember]
        MoveCallsToIts = 12,
        [EnumMember]
        ActivateCalls = 13,
        [EnumMember]
        AssignCalls = 14,
        [EnumMember]
        ChangePriorityOfCalls = 15,
        [EnumMember]
        ChangeShiftTypesOfCall = 16,
        [EnumMember]
        MovedAndReschedule = 17,
        [EnumMember]
        AddCall = 18,
        [EnumMember]
        UpdateCall = 19,
        [EnumMember]
        ChangeDiallingMode = 20,
        [EnumMember]
        ExpireByDialler = 21,
        [EnumMember]
        ReturnNotDialled = 22,
        [EnumMember]
        ExpiredCall = 23,
        [EnumMember]
        PromoteCall = 24,
        [EnumMember]
        TelephonyError = 25,
        [EnumMember]
        TerminateTask = 26,
        [EnumMember]
        NotConnectedCall = 27,
        [EnumMember]
        DisableByFcdDuringSample = 28,
        [EnumMember]
        DeleteByFcdDuringSample = 29,
        [EnumMember]
        SynchronizeEnableDisableCallState = 30,
        [EnumMember]
        SchedulingScriptExecutionError = 31,
        [EnumMember]
        DeleteCallByBlacklistInAddSample = 32,
        [EnumMember]
        UpdateBySampleUpdate = 33,
        [EnumMember]
        AddRecordFromConsole = 34,
        [EnumMember]
        AddRecordByInboundCall = 35,
        [EnumMember]
        InboundCall = 36,
        [EnumMember]
        InternalTransfer = 37,
        [EnumMember]
        DroppedByRespondent = 38,
        [EnumMember]
        EditCalls = 39,
        [EnumMember]
        EditCallHistory = 40,
        [EnumMember]
        DeleteCallHistory = 41,
        [EnumMember]
        SynchronizeRespondents = 42
    }
}