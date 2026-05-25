using System;
using System.Xml.Serialization;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

[XmlType("Parameters")]
public class EditCallsParameters : IAsyncOperationParameters
{
    public int SurveyId { get; set; }
    public BatchParameters BatchParameters { get; set; }
    public DateTime? TimeToCall { get; set; }
    public DateTime? TimeToExpire { get; set; }
    public int? CallState { get; set; }
    public int? CallPriority { get; set; }
    public int? ShiftType { get; set; }
    public int? ExtendedStatus { get; set; }
    public byte? DialingMode { get; set; }
}