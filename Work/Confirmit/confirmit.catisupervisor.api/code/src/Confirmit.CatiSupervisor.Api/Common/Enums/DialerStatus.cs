namespace Confirmit.CatiSupervisor.Api.Common.Enums
{
    /// <summary>
    /// Defines possible dialer statuses.
    /// </summary>
    public enum DialerStatus
    {
        /// <summary>
        /// Dialer is available in the system and operational
        /// </summary>
        ConnectedAndActivated,
        /// <summary>
        /// Dialer is available in the system but not operational
        /// </summary>
        ConnectedAndDeactivated,
        /// <summary>
        /// Dialer is not available in the system
        /// </summary>
        DisconnectedAndDeactivated,
        /// <summary>
        /// Dialer is not available in the system and system is trying to rich status ConnectedAndDeactivated
        /// </summary>
        DisconnectedTryingToConnect,
        /// <summary>
        /// Dialer is not available in the system and system is trying to rich status ConnectedAndActivated
        /// </summary>
        DisconnectedTryingToConnectAndActivate
    }
}
