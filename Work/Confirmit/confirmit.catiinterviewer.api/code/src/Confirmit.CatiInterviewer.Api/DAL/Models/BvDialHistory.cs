using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.DAL.Models;

public class BvDialHistory
{
    public int Id { get; set; }
    public CallTypes Type { get; set; }
    public int DialerId { get; set; }
    public int InitialSurveyId { get; set; }
    public string DialerTelephoneNumber { get; set; }
    public string RespondentTelephoneNumber { get; set; }
    public string InboundCallId { get; set; }
    public CallCompleteStatus CallCompleteStatus { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? AnswerTime { get; set; }
    public DateTime? FinishTime { get; set; }
    public string DialerCallerId { get; set; }
    public int RingTime { get; set; }
    public string JsonCallOutcomeMetadata { get; set; }
    public CallOutcome DialerCallOutcome { get; set; }
}