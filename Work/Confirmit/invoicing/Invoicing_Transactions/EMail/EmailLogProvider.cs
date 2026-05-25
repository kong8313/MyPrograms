using System;
using InvoicingTransactions.EMail.Interfaces;

namespace InvoicingTransactions.EMail
{
    public class EmailLogProvider : IEmailLogProvider
    {
        public void LogInfo(string site, string companyName, string message)
        {
            Logger.Info(site + ":" + companyName + ". " + message);
        }

        public void LogError(string site, string companyName, string message)
        {
            Logger.Error(site + ":" + companyName + ". " + message);
        }

        public void LogException(string site, string companyName, string message, Exception e)
        {
            Logger.Exception(e, site + ":" + companyName + ". " + message);
        }
    }
}
