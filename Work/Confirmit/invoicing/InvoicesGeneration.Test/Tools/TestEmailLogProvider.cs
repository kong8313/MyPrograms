using System;
using System.Collections.Generic;
using InvoicingTransactions.EMail.Interfaces;

namespace InvoicesGeneration.Test.Tools
{
    public class TestEmailLogProvider : IEmailLogProvider
    {
        public List<string> LogInfoList { get; set; }
        public List<string> LogErrorList { get; set; }
        public List<string> LogExceptionList { get; set; }


        public TestEmailLogProvider()
        {
            LogInfoList = new List<string>();
            LogErrorList = new List<string>();
            LogExceptionList = new List<string>();
        }

        public void LogInfo(string site, string company, string message)
        {
            LogInfoList.Add(message);
        }

        public void LogError(string site, string company, string message)
        {
            LogErrorList.Add(message);
        }

        public void LogException(string site, string companyName, string message, Exception e)
        {
            LogExceptionList.Add(message);
        }
    }
}
