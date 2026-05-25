using System;
using System.Collections.Generic;

namespace InvoicingTransactions.InvoiceLogic
{
    public class Company
    {
        public string NameFIRM { get; set; }

        public string NameREAL { get; set; }

        public string Password { get; set; }

        public double TotalCharge { get; set; }

        public List<ActivityType> ActivityList { get; set; }

        //It can be PayAsYouGo or Prepaid
        public string CompanyType { get; set; }

        //Prepaid
        public int NumTrans { get; set; }

        public DateTime DatePurchased { get; set; }

        public decimal RemainingTrans { get; set; }
    }
}