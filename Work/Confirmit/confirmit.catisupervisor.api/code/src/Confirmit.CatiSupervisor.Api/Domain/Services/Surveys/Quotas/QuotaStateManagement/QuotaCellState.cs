namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public enum QuotaCellState
{
    /// <summary>
    /// Opened in Confirmit
    /// </summary>
    PessimisticallyOpened = 0,

    /// <summary>
    /// LikelyToBecomeClosed in Confirmit
    /// </summary>
    OptimisticallyClosed = 1,

    /// <summary>
    /// Closed in Confirmit
    /// </summary>
    PessimisticallyClosed = 2,

    /// <summary>
    /// LikelyToStayOpen in Confirmit
    /// </summary>
    OptimisticallyOpened = 3
}