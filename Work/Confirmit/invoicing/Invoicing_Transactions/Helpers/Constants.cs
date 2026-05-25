namespace InvoicingTransactions.Helpers
{
    public class Constants
    {
        public class RuleConstants
        {
            public const int StartingRowRuleFile = 4;
            public const int StartingColumnActivityIdRulePrepaidFile = 9;
        }

        public class InvoiceConstants
        {
            public const int StartingColumnActivityId = 4;
            public const int StartingRowUnitCharge = 4;
            public const int StartingRowDescriptions = 5;
        }

        public class PrepaidConstants
        {
            public const int StartingRowPurchasedMainWorksheet = 5;
            public const int StartingRowProjectsDescDetailWorksheet = 7;
            public const int StartingRowProjectsDetailsWorksheet = 8;
            public const int StartingRowRemainingTrans = 6;
        }

        public class CompaniesConstants
        {
            public const int StartingRowCompaniesFile = 3;
        }

        public const string SourceFileInfo =
@"The directory containing the source files must include subdirectories for each year. Within each year subdirectory, there should be subdirectories for each month.
During execution, all non-alphanumeric symbols will be ignored, allowing month directories to take formats like 01_January, 03-March, 05May, and so forth.

Each month subdirectory must contain files corresponding to transactions received from the OPS team. For each site, there should be two files: <SourceFileName>.xlsx and
<SourceFileName>_Reportal.xlsx. For example, AUS.xlsx and AUS_Reportal.xlsx, GER.xlsx and GER_Reportal.xlsx, and so on.";
    }
}
