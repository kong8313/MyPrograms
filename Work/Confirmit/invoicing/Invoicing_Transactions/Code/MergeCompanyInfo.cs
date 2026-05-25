using System.Collections.Generic;

namespace InvoicingTransactions.Code
{
    /// <summary>
    /// Information about one merged company
    /// </summary>
    public class MergeCompanyInfo
    {
        /// <summary>
        /// Name of new merged company containing all data from merging companies
        /// </summary>
        public string MergeCompanyName { get; set; }

        /// <summary>
        /// Information about merging companies that will be merged into one new company
        /// </summary>
        public List<MergingCompanyInfo> MergingCompanyInfos { get; set; }

        public MergeCompanyInfo(string mergeCompanyName)
        {
            MergeCompanyName = mergeCompanyName;
            MergingCompanyInfos = new List<MergingCompanyInfo>();
        }
    }

    /// <summary>
    /// Information about one merging company
    /// </summary>
    public class MergingCompanyInfo
    {
        /// <summary>
        /// Real name of merging company
        /// </summary>
        public string RealCompanyName { get; set; }

        /// <summary>
        /// Alias of merging company in merged company
        /// </summary>
        public string Alias { get; set; }

        public MergingCompanyInfo(string realCompanyName, string alias)
        {
            RealCompanyName = realCompanyName;
            Alias = alias;
        }
    }
}