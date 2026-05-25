using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoicingTransactions.Code
{
    public class MassUploadInfo
    {
        public string CompanyName { get; set; }
        public string RealCompanyName => $"{CompanyName} ({SiteName} Site)";
        public string SiteName { get; set; }
        public TypeAction Action { get; set; }
        public int? UnitsPurchased { get; set; }
        public bool UnitsRollover { get; set; }
        public List<string> ProductAdded { get; set; }
        public List<string> ProductRemoved { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string AdditionalInfo { get; set; }

        public MassUploadInfo(object[] itemArray)
        {
            CompanyName = itemArray[0]?.ToString();
            if (CompanyName == null)
            {
                throw new InvocingAppException("Missing company name in the mass upload file. Execution stopped.");
            }

            SiteName = itemArray[1]?.ToString();
            if (SiteName == null)
            {
                throw new InvocingAppException("Missing site name in the mass upload file. Execution stopped.");
            }

            var action = itemArray[2]?.ToString();
            switch (action?.ToLower())
            {
                case "renewal":
                    Action = TypeAction.Renewal;
                    break;
                case "ad-hoc":
                case "adhoc":
                case "ad - hoc":
                    Action = TypeAction.AdHoc;
                    break;
                case "newclient":
                case "new client":
                    Action = TypeAction.CreateNew;
                    break;
                default:
                    throw new InvocingAppException($"{RealCompanyName} company has unknown type '{itemArray[2]}'. Execution stopped.");
            }

            UnitsPurchased = null;
            if (int.TryParse(itemArray[3]?.ToString(), out var unitsPurchased))
            {
                UnitsPurchased = unitsPurchased;
            }

            UnitsRollover = itemArray[4]?.ToString().ToLower().Trim() == "y";

            ProductAdded = itemArray[5] is DBNull
                ? new List<string>()
                : ((string)itemArray[5]).Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.ToLowerInvariant().Trim()).ToList();

            ProductRemoved = itemArray[6] is DBNull
                ? new List<string>()
                : ((string)itemArray[6]).Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.ToLowerInvariant().Trim()).ToList();
            
            StartDate = itemArray[7]?.ToString();
            if (!string.IsNullOrEmpty(StartDate) && !DateTime.TryParse(StartDate, out _))
            {
                throw new InvocingAppException($"'{RealCompanyName}' company has wrong start date. Execution stopped.");
            }

            EndDate = itemArray[8]?.ToString();
            if (!string.IsNullOrEmpty(EndDate) && !DateTime.TryParse(EndDate, out _))
            {
                throw new InvocingAppException($"'{RealCompanyName}' company has wrong end date. Execution stopped.");
            }

            AdditionalInfo = itemArray[9]?.ToString();
        }
    }

    public enum TypeAction
    {
        CreateNew,
        Renewal,
        AdHoc
    }
}
