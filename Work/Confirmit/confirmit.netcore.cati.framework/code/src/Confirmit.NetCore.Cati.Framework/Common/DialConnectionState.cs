namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum DialConnectionState
    {
        NotConnectedYet,
        Connected,
        Disconnected,
        Connecting,
    }

    public static class DialConnectionStateExtension
    {
        public static bool IsNotConnected(this DialConnectionState state) =>
            state == DialConnectionState.NotConnectedYet || state == DialConnectionState.Disconnected;

        public static bool IsInConnect(this DialConnectionState state) =>
            state == DialConnectionState.Connected || state == DialConnectionState.Connecting;
    }
}