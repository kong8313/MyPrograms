namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum CallCompleteStatus
    {
        Error = 0,
        NotConnected = 1,
        DropBySystem = 2,
        DropByRespondent = 3,
        CompleteByScript = 4,
        CompleteByConsole = 5,
        Terminated = 6
    }
}
