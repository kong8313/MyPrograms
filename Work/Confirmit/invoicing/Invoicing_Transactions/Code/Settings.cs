using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

namespace InvoicingTransactions.Code
{
    public class Settings
    {
        private static Settings _default;

        private readonly Configuration _configFile;
        private readonly KeyValueConfigurationCollection _settings;

        public Settings()
        {
            _configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            _settings = _configFile.AppSettings.Settings;
        }

        public static Settings Default => _default ?? (_default = new Settings());

        public bool MinimumTransactions
        {
            get => Convert.ToBoolean(_settings["MinimumTransactions"].Value);
            set => _settings["MinimumTransactions"].Value = value.ToString();
        }

        public int MinimumNumberTransactions
        {
            get => Convert.ToInt32(_settings["MinimumNumberTransactions"].Value);
            set => _settings["MinimumNumberTransactions"].Value = value.ToString();
        }

        public bool ExcludeNULLs
        {
            get => Convert.ToBoolean(_settings["ExcludeNULLs"].Value);
            set => _settings["ExcludeNULLs"].Value = value.ToString();
        }

        public string SourceFilesFolder
        {
            get => _settings["SourceFilesFolder"].Value;
            set => _settings["SourceFilesFolder"].Value = value;
        }

        public string PivotTablesFolder
        {
            get => _settings["PivotTablesFolder"].Value;
            set => _settings["PivotTablesFolder"].Value = value;
        }

        public string RuleFilesFolder
        {
            get => _settings["RuleFilesFolder"].Value;
            set => _settings["RuleFilesFolder"].Value = value;
        }

        public string InvoicesFolder
        {
            get => _settings["InvoicesFolder"].Value;
            set => _settings["InvoicesFolder"].Value = value;
        }

        public string InvoiceTemplateFilePath
        {
            get => _settings["InvoiceTemplateFilePath"].Value;
            set => _settings["InvoiceTemplateFilePath"].Value = value;
        }

        public string FromEmail
        {
            get => _settings["FromEmail"].Value;
            set => _settings["FromEmail"].Value = value;
        }

        public string CompaniesFilePath
        {
            get => _settings["CompaniesFilePath"].Value;
            set => _settings["CompaniesFilePath"].Value = value;
        }

        public string MassUploadFilePath
        {
            get => _settings["MassUploadFilePath"].Value;
            set => _settings["MassUploadFilePath"].Value = value;
        }

        public string SendGridApiKey => _settings["SendGridApiKey"].Value;

        public bool DefaultExcludeNulls
        {
            get => Convert.ToBoolean(_settings["DefaultExcludeNulls"].Value);
            set => _settings["DefaultExcludeNulls"].Value = value.ToString();
        }

        public bool DefaultMinimumTrans
        {
            get => Convert.ToBoolean(_settings["DefaultMinimumTrans"].Value);
            set => _settings["DefaultMinimumTrans"].Value = value.ToString();
        }

        public int DefaultMinimumNumberTransactions
        {
            get => Convert.ToInt32(_settings["DefaultMinimumNumberTransactions"].Value);
            set => _settings["DefaultMinimumNumberTransactions"].Value = value.ToString();
        }

        public string LookUpColumnNULLS
        {
            get => _settings["LookUpColumnNULLS"].Value;
            set => _settings["LookUpColumnNULLS"].Value = value;
        }
        
        public string TransactionsFileName
        {
            get => _settings["TransactionsFileName"].Value;
            set => _settings["TransactionsFileName"].Value = value;
        }

        public string TransactionsFilePath => Path.Combine(PivotTablesFolder, TransactionsFileName);

        public bool UploadRemainingTransactions
        {
            get => Convert.ToBoolean(_settings["UploadRemainingTransactions"].Value);
            set => _settings["UploadRemainingTransactions"].Value = value.ToString();
        }

        public string SummaryReportLogsPath
        {
            get => _settings["SummaryReportLogsPath"].Value;
            set => _settings["SummaryReportLogsPath"].Value = value;
        }

        public string SendingMailLogsPath
        {
            get => _settings["SendingMailLogsPath"].Value;
            set => _settings["SendingMailLogsPath"].Value = value;
        }

        public List<SiteInfo> Sites
        {
            get 
            { 
                return _settings["Sites"].Value.Split(',')
                    .Select(siteInfo => siteInfo.Split(':'))
                    .Select(siteData => new SiteInfo { SiteName = siteData[0], SourceFileName = siteData[1] }).ToList();
            }

            set
            {
                var result = new StringBuilder();
                foreach (var item in value)
                {
                    result.Append(item.SiteName + ":" + item.SourceFileName + ",");
                }

                _settings["Sites"].Value = result.ToString().TrimEnd(',');
                Save();
            }
        }

        public List<string> GetRuleFiles(string site)
        {
            var pattern = $"*Rules*_{site}_*.xls";
            var content = new List<string>();

            if (string.IsNullOrEmpty(RuleFilesFolder) || !Directory.Exists(RuleFilesFolder))
            {
                return content;
            }

            return Directory.EnumerateFiles(RuleFilesFolder, pattern).ToList();

        }
       
        public void Save()
        {
            _configFile.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection(_configFile.AppSettings.SectionInformation.Name);
        }
    }
}
