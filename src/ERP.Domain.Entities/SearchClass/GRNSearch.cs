using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class GRNSearch : DataTablesSearchOptions
    {
        public long SupplierID { get; set; }
        public string GRNNO { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }
        public string Session_Year { get; set; }
        public string ChallanNo { get; set; }
        public string BillNo { get; set; }
        public string PONO { get; set; }
        public string RMName { get; set; }
        public int ChkGRNDateFromInt { get; set; }
        public DateTime GRNDateFrom { set; get; }

        public int ChkGRNDateToInt { get; set; }
        public DateTime GRNDateTo { set; get; }

        public int PO_JW { get; set; }
        public long GRNId { get; set; }

        public long GRNBranchID { get; set; }
        public long SourceBranchId { get; set; }
        public long BranchID { get; set; }
        public int UserID { get; set; }

        public long GRNApprovel { get; set; }
        public long RMSubCategoryID { set; get; }
        public long RMCategoryID { set; get; }
    }
    public class JsonForGRN
    {
        public List<ViewGRNList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForGRNMasterList
    {
        public List<ViewGRNMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForViewGRNApprovalList
    {
        public List<ViewGRNApprovalList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
