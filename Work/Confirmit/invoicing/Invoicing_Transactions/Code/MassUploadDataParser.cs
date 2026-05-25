using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace InvoicingTransactions.Code
{
    public class MassUploadDataParser
    {
        public static List<MassUploadInfo> LoadMassUploadInfoFromMassUploadInfoDataTable(DataTable massUploadInfoData)
        {
            var massUploadInfo = new List<MassUploadInfo>();

            if (!massUploadInfoData.Rows[0].ItemArray[0].ToString().Trim().ToLowerInvariant().Contains("account name") ||
                !massUploadInfoData.Rows[0].ItemArray[1].ToString().Trim().ToLowerInvariant().Contains("site name") ||
                !massUploadInfoData.Rows[0].ItemArray[2].ToString().Trim().ToLowerInvariant().Contains("type") ||
                !massUploadInfoData.Rows[0].ItemArray[3].ToString().Trim().ToLowerInvariant().Contains("units purchased") ||
                !massUploadInfoData.Rows[0].ItemArray[4].ToString().Trim().ToLowerInvariant().Contains("units rollover") ||
                !massUploadInfoData.Rows[0].ItemArray[5].ToString().Trim().ToLowerInvariant().Contains("products added") ||
                !massUploadInfoData.Rows[0].ItemArray[6].ToString().Trim().ToLowerInvariant().Contains("products removed") ||
                !massUploadInfoData.Rows[0].ItemArray[7].ToString().Trim().ToLowerInvariant().Contains("start date") ||
                !massUploadInfoData.Rows[0].ItemArray[8].ToString().Trim().ToLowerInvariant().Contains("end date") ||
                !massUploadInfoData.Rows[0].ItemArray[9].ToString().Trim().ToLowerInvariant().Contains("additional info"))
            {
                throw new Exception($"Mass upload file has unexpected structure. There should be 'Account Name', 'Site Name', 'Type (Renewal / Ad-hoc / New Client)', 'Units Purchased', 'Units Rollover (Y/N)', 'Products Added', 'Products Removed', 'Start Date', 'End Date', 'Additional Info' titles for the first ten columns.");
            }

            var currentRow = 1;
            while (currentRow < massUploadInfoData.Rows.Count &&
                   !string.IsNullOrWhiteSpace(massUploadInfoData.Rows[currentRow].ItemArray[0].ToString()))
            {
                var massUploadItem = new MassUploadInfo(massUploadInfoData.Rows[currentRow].ItemArray);

                massUploadInfo.Add(massUploadItem);
                currentRow++;
            }

            return massUploadInfo;
        }

        public static Dictionary<string, List<MassUploadInfo>> GetDataForChangeRuleFiles(List<MassUploadInfo> massUploadInfos)
        {
            var result = new Dictionary<string, List<MassUploadInfo>>();

            var filteredMassUploadInfo = RemoveDuplicates(massUploadInfos.Where(m => m.ProductAdded.Count > 0 || m.ProductRemoved.Count > 0 || m.Action == TypeAction.CreateNew));

            foreach (var massUploadInfo in filteredMassUploadInfo)
            {
                if (!result.ContainsKey(massUploadInfo.SiteName))
                {
                    result.Add(massUploadInfo.SiteName, new List<MassUploadInfo>());
                }

                result[massUploadInfo.SiteName].Add(massUploadInfo);
            }

            return result;
        }

        public static List<MassUploadInfo> GetDataForChangeCompaniesFile(List<MassUploadInfo> massUploadInfos)
        {
            return RemoveDuplicates(massUploadInfos.Where(m => m.Action == TypeAction.CreateNew || m.Action == TypeAction.Renewal));
        }

        public static List<MassUploadInfo> GetDataForChangeInvoiceFiles(List<MassUploadInfo> massUploadInfos)
        {
            return RemoveDuplicates(massUploadInfos.Where(m => (m.Action == TypeAction.Renewal || m.Action == TypeAction.AdHoc) && m.UnitsPurchased != null));
        }

        private static List<MassUploadInfo> RemoveDuplicates(IEnumerable<MassUploadInfo> massUploadInfos)
        {
            var result = new List<MassUploadInfo>();

            foreach (var massUploadInfo in massUploadInfos)
            {
                if (result.All(x => x.CompanyName != massUploadInfo.CompanyName 
                                    || x.SiteName != massUploadInfo.SiteName 
                                    || x.Action != massUploadInfo.Action))
                {
                    result.Add(massUploadInfo);
                }
            }

            return result;
        }
    }
}