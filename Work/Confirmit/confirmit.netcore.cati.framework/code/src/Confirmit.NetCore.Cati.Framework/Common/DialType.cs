namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum DialType
    {
        Automatic = 0, //We can use automatic dialing for interviews with such dial type
        Manual = 1, //We can't use automatic dial
        Assisted = 2//equates to Manual Dialing for cellphones using Agent-Assistance
    }
}
