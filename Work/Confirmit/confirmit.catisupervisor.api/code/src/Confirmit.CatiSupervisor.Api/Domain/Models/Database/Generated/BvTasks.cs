using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTasks
{
    public int SurveySid { get; set; }

    public int InterviewId { get; set; }

    public int PersonSid { get; set; }

    public DateTime? TimeCallDelivered { get; set; }

    public string State { get; set; }

    public DateTime? TimeStateChanged { get; set; }

    public int TzId { get; set; }

    public int DiallingMode { get; set; }

    public int CallOutcome { get; set; }

    public byte InterviewState { get; set; }

    public byte StatusLogout { get; set; }

    public byte LoggedInToDialerState { get; set; }

    public bool IsLoginRctoDialer { get; set; }

    public int? CallId { get; set; }

    public DateTime? LastKeepAliveTime { get; set; }

    public int ProblemId { get; set; }

    public DateTime? LockTime { get; set; }

    public string StationId { get; set; }

    public DateTime? StartTime { get; set; }

    public Guid? AuthenticationKey { get; set; }

    public DateTime StartSessionTime { get; set; }

    public byte[] EncryptionKey { get; set; }

    public byte[] EncryptionIv { get; set; }

    public int DialerId { get; set; }

    public string StationExtensionNumber { get; set; }

    public bool IsDialerAgentLocal { get; set; }

    public int CallCenterId { get; set; }

    public int SessionId { get; set; }

    public int NewSurveySid { get; set; }

    public byte DialTypeId { get; set; }

    public DateTime? OpenEndReviewStartTime { get; set; }

    public DateTime? CurrentUtcTime { get; set; }

    public byte CallType { get; set; }

    public int? LinkedCallId { get; set; }

    public string LinkedChain { get; set; }

    public int? LinkedInterviewSessionId { get; set; }

    public int? SelectedSurveyId { get; set; }

    public string JsonContext { get; set; }

    public byte CallConnectionState { get; set; }

    public int? BreakTypeId { get; set; }

    public bool IsWebConsole { get; set; }

    public string JsonWebConsoleState { get; set; }
}
