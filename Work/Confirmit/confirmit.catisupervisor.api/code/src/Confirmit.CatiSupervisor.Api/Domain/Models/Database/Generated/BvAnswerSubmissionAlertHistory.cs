using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAnswerSubmissionAlertHistory
{
    public int? PersonId { get; set; }

    public DateTime? SubmissionTime { get; set; }

    public string QuestionId { get; set; }

    public int? SurveyId { get; set; }

    public int? InterviewId { get; set; }

    public int? AnswerDuration { get; set; }

    public bool? AnswerSubmissionAlert { get; set; }

    public bool? QuickAnswerSubmissionAlert { get; set; }

    public byte InterviewState { get; set; }
}
