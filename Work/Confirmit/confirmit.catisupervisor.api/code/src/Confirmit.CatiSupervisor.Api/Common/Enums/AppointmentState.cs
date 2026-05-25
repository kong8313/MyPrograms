namespace Confirmit.CatiSupervisor.Api.Common.Enums;

/// <summary>
/// Appointment state
/// </summary>
public enum AppointmentState
{
    /// <summary>
    /// No call has been created for this appointment
    /// </summary>
    ActiveWithoutCall = 0,

    /// <summary>
    /// Call exists for this appointment
    /// </summary>
    ActiveWithCall = 1,

    /// <summary>
    /// There was a call in the past for this appointment
    /// </summary>
    Expired = 2
}