using System;
using System.ComponentModel;

namespace Confirmit.CatiSupervisor.Api.Common.Enums
{
    public enum FilterOperator
    {
        [Description("<")]
        Less = 1,

        [Description(">")]
        Bigger = 2,

        [Description("=")]
        Equal = 3,

        [Description("<=")]
        LessEqual = 4,

        [Description(">=")]
        BiggerEqual = 5,

        [Description("<>")]
        NotEqual = 6,

        [Description("LIKE")]
        Like = 7,

        [Description("SUBFILTER")]
        Subfilter = 8,

        [Description("IsNullOrEmpty")]
        IsNullOrEmpty = 9,

        [Description("!")]
        Not = 10,

        [Description("IN")]
        In = 11,

        [Description("NOT IN")]
        NotIn = 12,
    }

    public enum AndOrOperator
    {
        Or,
        And,
    }

    [Flags]
    public enum TableTypes
    {
        Subfilter = 0,
        Interview = 1,
        Call = 2,
        Appointment = 4,
        QSLVariables = 8,
        Quotas = 0x10,
        Container = 0x20,
        ShiftType = 0x40,
        Resource = 0x80,
        Web = 0x100,
        CFVariables = 0x200,
        Expression = 0x400,
        State = 0x800 | Interview,
        Timezone = 0x1000 | Interview,
        InnerShiftType = 0x2000,
        Person = 0x4000,
    };

    public enum VariableTypes
    {
        Subfilter = 0,
        Integer,
        String,
        Date,
        Decimal,
        PredefinedValue,
    }

    public enum SortingType
    {
        Asc,
        Desc,
    }

    public enum SearchPredefinedDate
    {
        /// <summary>
        /// No filtering.
        /// </summary>
        All = 0,

        /// <summary>
        /// Today.
        /// </summary>
        Today,

        /// <summary>
        /// Today and yesterday.
        /// </summary>
        LastTwoDays,

        TodayMinus1,

        TodayMinus2,

        TodayMinus3,

        TodayMinus4,

        TodayMinus5,

        TodayMinus6,

        TodayMinus7,

        /// <summary>
        /// Current week from monday.
        /// </summary>
        ThisWeek,

        /// <summary>
        /// Current month.
        /// </summary>
        ThisMonth,

        /// <summary>
        /// Current month and 2 previous.
        /// </summary>
        LastThreeMonths,

        /// <summary>
        /// Current month and 5 previuos.
        /// </summary>
        LastSixMonths,

        /// <summary>
        /// Current year.
        /// </summary>
        ThisYear,
    }

    [Flags]
    public enum FilterGenerateMode
    {
        AllInterviewIds = 1,
        ScheduledInterviews = 3,
        SuspendedInterviews = 4,

        AllInterviews = 5,
        ScheduledInterviewIds = 8,
        SuspendedInterviewIds = 9,

        AllInterviewStates = 10,

        HighPriorityInterviews = 11,
        HighPriorityInterviewIds = 12,

        SentToDialerInterviews = 13,
        SentToDialerInterviewIds = 14,

        CallsAvailableNow = 15,
    }
}
