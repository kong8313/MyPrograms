namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum DialingMode
    {
        /// <summary>
        /// 
        /// </summary>
        Undefined = 0,
        /// <summary>
        /// Manual means dialer is not used
        /// </summary>
        Manual = 1,

        /// <summary>
        /// Preview: dial to respondent during an interview
        /// </summary>
        Preview = 2,

        /// <summary>
        /// Automatic: interview is started only when respondent is connected.
        /// </summary>
        Automatic = 3,

        /// <summary>
        /// Predictive: interview is started only when respondent is connected, dialer predictive algorithms is used to delevier calls to agens.
        /// </summary>
        Predictive = 4,

        /// <summary>
        /// Special Dial: additional interview dialing mode to separate dialing to cell phones.
        /// </summary>
        SpecialDial = 5
    }
}
