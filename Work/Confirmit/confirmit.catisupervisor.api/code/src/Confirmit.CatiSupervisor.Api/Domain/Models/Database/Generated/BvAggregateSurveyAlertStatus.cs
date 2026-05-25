using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAggregateSurveyAlertStatus
{
    public int Sid { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int InterviewersLoggedCount { get; set; }

    public int InterviewersLoggedCountPrev { get; set; }

    public DateTime? NextAppointmentTime { get; set; }

    public int TotalSampleSize { get; set; }

    public int ScheduledCallsCount { get; set; }

    public int ScheduledCallsCountPrev { get; set; }

    public int SuspendedCallsCount { get; set; }

    public int SuspendedCallsCountPrev { get; set; }

    public int MinutesSpentWorkingOnSurvey { get; set; }

    public int AssignedInterviewersCount { get; set; }

    public int StrikeRate { get; set; }

    public int CountCalls { get; set; }

    public int AvgDuration { get; set; }

    public int AlertStatusOfInterviewersLoggedCount { get; set; }

    public int AlertStatusOfNextAppointmentTime { get; set; }

    public int AlertStatusOfTotalSampleSize { get; set; }

    public int AlertStatusOfScheduledCallsCount { get; set; }

    public int AlertStatusOfSuspendedCallsCount { get; set; }

    public int AlertStatusOfMinutesSpentWorkingOnSurvey { get; set; }

    public int AlertStatusOfAssignedInterviewersCount { get; set; }

    public int AlertStatusOfStrikeRate { get; set; }

    public int AlertStatusOfCountCalls { get; set; }

    public int MaxStatusOfItsalerts { get; set; }

    public int StrikeRate1h { get; set; }

    public int CountCalls1h { get; set; }

    public int AvgDuration1h { get; set; }

    public int MinutesSpentWorkingOnSurveyInDay { get; set; }

    public int AlertStatusOfStrikeRate1h { get; set; }

    public int AlertStatusOfCountCalls1h { get; set; }

    public virtual BvSurvey SidNavigation { get; set; }
}
