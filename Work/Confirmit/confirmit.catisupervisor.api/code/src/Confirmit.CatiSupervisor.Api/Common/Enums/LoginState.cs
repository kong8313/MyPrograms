namespace Confirmit.CatiSupervisor.Api.Common.Enums
{

    /// <summary>
    /// All possible login states (used both for login state and dialer login state).
    /// </summary>
    public enum LoginState
    {
        NOT_LOGGED_IN = 0,
        LOGGING_IN = 1,
        LOGGED_IN = 2,
        PENDING_LOGOUT = 3, //is used only for statusLogout and is not used in DialerLogin
        LOGGING_OUT = 4,
        PENDING_BREAK = 5, //is used only for statusLogout and is not used in DialerLogin
        BREAK = 6, //is used only for statusLogout and is not used in DialerLogin
    }
}