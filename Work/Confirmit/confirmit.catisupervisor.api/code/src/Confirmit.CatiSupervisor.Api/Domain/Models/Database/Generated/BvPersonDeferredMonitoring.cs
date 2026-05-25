using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonDeferredMonitoring
{
    public int Id { get; set; }

    public int PersonSid { get; set; }

    public int InterviewId { get; set; }

    public int SurveySid { get; set; }

    public DateTime TimeStamp { get; set; }

    public bool HasAudio { get; set; }

    public byte[] EventsFile { get; set; }

    public string StartingFile { get; set; }

    public bool IsRecording { get; set; }

    public bool IsComplete { get; set; }

    public DateTime ClientTimeUtc { get; set; }

    public DateTime ServerTimeUtc { get; set; }

    public bool RequestAudio { get; set; }

    public int? CallId { get; set; }

    public int? ExtendedStatus { get; set; }

    public int CallCenterId { get; set; }

    public string RespondentName { get; set; }

    public string TelephoneNumber { get; set; }

    public int InterviewDuration { get; set; }

    public DateTime RecordCreationTime { get; set; }

    public bool IsOldInterface { get; set; }

    public bool IsRetained { get; set; }

    public string Comment { get; set; }
}
