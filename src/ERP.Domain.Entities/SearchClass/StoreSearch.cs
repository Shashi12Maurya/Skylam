using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class StoreSearch : DataTablesSearchOptions
    {
        public long ContractorId { get; set; }
        public long SupplierID { get; set; }
        public string IssueNo { get; set; }
        public string GRNNO { get; set; }
        public string Rack { get; set; }
        public long CategoryID { get; set; }
        public long SubCategoryID { get; set; }
        public string RawMaterial { get; set; }
        public string WorkPlan { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }
        public string Session_Year { get; set; }
        public long DepartmentId { get; set; }
        public long BranchId { get; set; }
        public string ReqRMNo { get; set; }
        public string RMFor { get; set; }
        public string ReturnRMNo { get; set; }
        public string ReturnRMRecvNo { get; set; }
        public string ReqRMIssueNo { get; set; }
        public string RTSNo { get; set; }
        public string PONO { get; set; }
        public string StoreKeepingNO { get; set; }

        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        public string RMName { get; set; }
        public string RackNo { get; set; }
        public string LotNo { get; set; }
        public int StockType { get; set; } // increment/damage/decrement



        public string RTSGRNNo { get; set; }
        public string BillNo { get; set; }
        public string ChallanNo { get; set; }
        public int RequestBranchId { get; set; }
        public int RequestToBranchId { get; set; }

        public string StockTransferIssueNo { get; set; }
        public string PRNo { get; set; }
        public string WPRequisitionNo { get; set; }
        public long FitemId { get; set; }
        public int IssueType { get; set; }
        public int UserID { get; set; }
        public long RitemId { get; set; }
        public int StoreId { set; get; }
        public long ShiftId { set; get; }
        public long StoreKeepingID { set; get; }
        public long RMCategoryId { set; get; }
        public long RMSubCategoryID { set; get; }

        public long RackId { get; set; }
    }

    public class JsonForStorekeepingList
    {
        public List<ViewStoreKeeping> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }


    public class JsonForIssueList
    {
        public List<ViewIssueRMWP> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForReturnRMWP
    {
        public List<ViewReturnRMWP> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForRequestRM
    {
        public List<ViewRequestRM> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForRequestRMIssue
    {
        public List<ViewRequestRMIssue> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForReturnRMRecv
    {
        public List<ViewReturnRMRecv> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForStockTransferRequest
    {
        public List<ViewStockTransferRequest> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForStockTransferIssue
    {
        public List<ViewStockTransferIssue> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForIssueRMForSample
    {
        public List<ViewIssueRMForSampleMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForIssueRMForSampleReturn
    {
        public List<ViewIssueRMForSampleReturn> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
