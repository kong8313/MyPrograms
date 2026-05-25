using System;

namespace InvoicingTransactions.EMail.Interfaces
{
    public interface IEmailLogProvider
    {
        void LogInfo(string site, string companyName, string message);
        void LogError(string site, string companyName, string message);
        void LogException(string site, string companyName, string message, Exception e);
    }
}
