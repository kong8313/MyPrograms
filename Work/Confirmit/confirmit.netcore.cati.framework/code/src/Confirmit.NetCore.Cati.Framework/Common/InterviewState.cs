namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum InterviewState
    {
        NO_CALLS = 0,
        SELECTING = 1,
        WAITING = 2,
        DIALLING = 3,
        INTERVIEWING = 4,
        OPENEND_REVIEW = 5,
        INTERVIEW_WRAP_UP = 6,
        REDIALLING = 7,
        INTERVIEWING_INBOUND = 8,            //currently used only in interviewers activities view
        OUTGOING_TRANSFER = 9,
        INCOMING_TRANSFER = 10
    }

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