namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

/// <summary>
/// Specifies the format in which time is represented.
/// </summary>
public enum TimeRepresentationType
{
    /// <summary>
    /// Represents time as a decimal value. For example, 14.5 hours corresponds to 14 hours and 30 minutes, 5.5 minutes corresponds to 5 minutes and 30 seconds
    /// </summary>
    Decimal,

    /// <summary>
    /// Represents time as a formatted string in the format "HH:mm:ss" for hours and "mm:ss" for minutes. For example, "14:30:00" hours string corresponds to 14 hours and 30 minutes, "05:30" minutes string corresponds to 5 minutes and 30 seconds.
    /// </summary>
    DateTimeString
}
