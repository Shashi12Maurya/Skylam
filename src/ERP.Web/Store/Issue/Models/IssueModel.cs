using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Issue.Models
{
    public class IssueModel
    {
        //IssueMaster
        public long IssueID { get; set; }
        public long IssueSNo { get; set; }
        [Display(Name = "Issue No.")]
        public string IssueNo { get; set; }
        [Display(Name = "Plan No.")]
        public long PlanId { get; set; }
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; }
        [Display(Name = "Issue By")]
        public string IssueBy { get; set; }
        [Display(Name = "Receive By")]
        public string ReceiveBy { get; set; }
        public int ExtraIssue { get; set; }
        [Display(Name = "Issue Remark")]
        public string Comments { get; set; }
        public int PCKIssue { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }

        public SelectList PlanNoList { get; set; }

        public List<IssueChildModel> IssueChildModel { get; set; }
        public List<IssueRMModel> IssueRMModel { get; set; }

        [Display(Name = "Current Stock")]
        public double CurrentStock { get; set; }
        [Display(Name = "Reserve Stock")]
        public double ReserveStock { get; set; }

        //Issue Child
        [Display(Name = "Issue Qty")]
        public double IssueQty { get; set; }
        public double ReqQty { get; set; }
        public double ReserveQty { get; set; }
        public double BalanceQty { get; set; }
        public double IssueQtyPUnit { get; set; }

        [Display(Name = "IssueSide")]
        public double IssueSide { get; set; }

        [Display(Name = "RM Remark")]
        public string RMRemark { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }

        //Supplier
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { get; set; }

        //Rack
        [Display(Name = "Rack No.")]
        public long RackId { get; set; }
        public SelectList RackList { get; set; }
        public string Rack { get; set; }

        //Rack
        //[Display(Name = "Batch/LotNo")]
        //public string Batch_LotNo { get; set; }
        //public SelectList Batch_LotNoList { get; set; }
        [Display(Name = "Lot No")]
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }
        [Display(Name = "Lot No")]
        public int LotId { get; set; }
        //Ritem
        [Display(Name = "Raw Material")]
        public long RitemId { get; set; }
        public string RawMaterial { get; set; }
        public string CostUnitSName { get; set; }
        public string PUnitSName { get; set; }


        //Contractor
        [Display(Name = "Contractor")]
        public long ContractorID { get; set; }
        [Display(Name = "Contractor")]
        public string ContractorName { get; set; }
        public SelectList ContractorList { get; set; }

        public double ReturnQty { get; set; }

        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryID { get; set; }


        [Display(Name = "Request No")]
        public string ReqRMNo { get; set; }
        public long ReqRMSNo { get; set; }
        [Display(Name = "Request Date")]
        public DateTime ReqRMDate { get; set; }
        [Display(Name = "Request Remark")]
        public string ReqRMRemark { get; set; }
        [Display(Name = "Request For")]
        public int ReqFor { get; set; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }
        public SelectList ReqForList { set; get; }

        public long ReqRMID { get; set; }
        public SelectList ReqRMNoList { set; get; }
        [Display(Name = "RM Issue No")]
        public string ReqRMIssueNo { get; set; }

        public long ReturnRMID { get; set; }
        public SelectList RetRMNoList { set; get; }
        public string RetRMRcvNo { get; set; }
        public long ReqRMChildId { get; set; }

        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        public string WorkPlan { get; set; }
        public string RMFor { get; set; }
        public string ReturnRMNo { get; set; }
        public string ReturnRMRecvNo { get; set; }

        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        //Department
        [Display(Name = "To Department")]
        public long DepartmentId { get; set; }
        public string Department { get; set; }
        public SelectList DepartmentList { get; set; }
        public SelectList ProcessNoList { get; set; }
        [Display(Name = "Process No")]
        public long PRMasterId { get; set; }
        public string PRNo { get; set; }
        public string ProcessName { get; set; }
        [Display(Name = "IssueTo")]
        public string IssueTo { get; set; }
        public string Unit { get; set; }
        public int IssueType { get; set; }
        public SelectList IssueTypeList { get; set; }
        public SelectList PRRecvNoWithProcessList { get; set; }
        public int ExtraIssueReasonId { get; set; }
        public SelectList ExtraIssueReasonList { get; set; }
        public double TotalIssueQty { get; set; }
        public string Remark { get; set; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public SelectList BranchList { get; set; }
        [Display(Name = "Requisition")]
        public long WPRequisitionId { get; set; }
        public SelectList WPRequisitionNoList { get; set; }
        [Display(Name = "Requisition No.")]
        public string WPRequisitionNo { get; set; }
        public int StoreId { set; get; }
        public string StoreName { set; get; }
        public SelectList StoreNameList { set; get; }

        public long ShiftId { get; set; }
        public SelectList ShiftList { set; get; }
    }

    public partial class IssueChildModel
    {
        //IssueChild
        public long IssueChildID { get; set; }
        public long IssueID { get; set; }
        public double IssueQty { get; set; }
        public double ReqQty { get; set; }

        public long RitemId { get; set; }
        public long SupplierId { get; set; }
        public long RackId { get; set; }
        public double IssueSide { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public string RitemName { get; set; }
        public string RitemCode { get; set; }
        public string RMRemark { get; set; }
        public string Unit { get; set; }
        public long ReqRMChildId { get; set; }
        public string LotNo { get; set; }

        public double Rate { get; set; }
        public double Amount { get; set; }

        public int IssueType { get; set; }
        public int IssueReason { get; set; }
        public long PRMasterId { get; set; }
    }

    public partial class IssueRMModel
    {
        public long RItemID { get; set; }
        public string Full_Name { get; set; }
        public string RMCode { get; set; }
        public double RequiredQty { set; get; }
        public string RequiredQtyUnit { set; get; }
        public int CostUnit { get; set; }
        public string CostUnitName { get; set; }
        public string CostUnitSName { get; set; }
        public string Title { get; set; }
        public double ReserveQty { set; get; }
        public double IssueQty { set; get; }
        public double BalanceQty { set; get; }
        public double RMStock { set; get; }
        public double RMCAmount { get; set; }
        public double IssueAmount { get; set; }
        public double ScrapUsesQty { set; get; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string LotNo { get; set; }
        public double CurrentStock { get; set; }
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public double Rate { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public bool ChkCheckRow { get; set; }
    }

    #region StockTransfer
    public class StockTransferRequestModel
    {

        public int EditMode { set; get; }
        public long StockTransferRequestId { get; set; }
        [Display(Name = "Request No.")]
        public string StockTransferRequestNo { get; set; }
        public long StockTransferRequestSNo { get; set; }
        [Display(Name = "Date")]
        public DateTime StockTransferRequestDate { get; set; }
        [Display(Name = "Request Branch")]
        public long RequestBranchId { get; set; }
        [Display(Name = "Request TO")]
        public long RequestToBranchId { get; set; }
        [Display(Name = "Remark (if any)")]
        public string RequestRemark { get; set; }

        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        [Display(Name = "RM Sub Category")]
        public long SubCategoryID { get; set; }


        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        [Display(Name = "Session Year")]
        public string SessionYear { get; set; }
        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        //Ritem
        public long RitemId { get; set; }
        public string RawMaterial { get; set; }
        [Display(Name = "RM Remark")]
        public string RMRemark { get; set; }
        public double RequestQty { get; set; }
        public string Unit { get; set; }

        public SelectList RequestBranchList { get; set; }
        public SelectList RequestToBranList { get; set; }
        public SelectList RMList { set; get; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }

        public List<StockTransferReqChildModel> StockTransferReqChildModel { get; set; }

    }
    public partial class StockTransferReqChildModel
    {
        public long StockTransferRequestChildId { get; set; }
        public string RawMaterial { get; set; }
        public long RitemId { get; set; }
        public string RitemRemark { get; set; }
        public double RequestQty { get; set; }
        public string Unit { get; set; }
    }


    public class StockTransferIssueModel
    {
        public bool EditMode { set; get; }
        public long StockTransferIssueId { get; set; }
        [Display(Name = "Issue No.")]
        public string StockTransferIssueNo { get; set; }
        [Display(Name = "G.P No.")]
        public string GPNo { get; set; }
        [Display(Name = "Vehical No")]
        public string VehicalNo { get; set; }
        [Display(Name = "Request No")]
        public long StockTransferRequestId { get; set; }
        [Display(Name = "Transport")]
        public int TransportId { get; set; }
        [Display(Name = "Issue Date")]
        public DateTime StockTransferIssueDate { get; set; }
        [Display(Name = "Supply Date")]
        public DateTime SupplyDate { get; set; }
        [Display(Name = "G.P Date")]
        public DateTime GPDate { get; set; }

        //Supplier
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { get; set; }

        //Rack
        [Display(Name = "Rack No.")]
        public long RackId { get; set; }
        public SelectList RackList { get; set; }
        public string Rack { get; set; }

        //Lot
        [Display(Name = "Lot No")]
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }
        [Display(Name = "Lot No")]
        public int LotId { get; set; }

        [Display(Name = "Current Stock")]
        public double CurrentStock { get; set; }


        [Display(Name = "Issue Qty")]
        public double IssueQty { get; set; }
        public double ReqQty { get; set; }
        public double ReserveQty { get; set; }
        public double BalanceQty { get; set; }
        public double IssueQtyPUnit { get; set; }


        public long RitemId { get; set; }
        public string RawMaterial { get; set; }
        public string CostUnitSName { get; set; }
        public string PUnitSName { get; set; }
        public long StockTransferRequestChildId { get; set; }

        [Display(Name = "Request Branch")]
        public long RequestBranchId { get; set; }
        [Display(Name = "Request TO")]
        public long RequestToBranchId { get; set; }

        public SelectList StockTranferRequestList { get; set; }
        public SelectList TransportList { get; set; }


        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        [Display(Name = "RM Sub Category")]
        public long SubCategoryID { get; set; }


        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        [Display(Name = "Session Year")]
        public string SessionYear { get; set; }
        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }


        [Display(Name = "HSN")]
        public string HSNCode { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public string TaxFullName { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double AfterTax { get; set; }

        public double TotalAmount { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public double TotalAmountAfterTax { get; set; }
        public string AmountInWords { get; set; }

        public SelectList RequestBranchList { get; set; }
        public SelectList RequestToBranList { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }

        [Display(Name = "Branch")]
        public long IssueBranchId { get; set; }
        public SelectList IssueBranchList { get; set; }

        public long IssueToBranchId { get; set; }
        public SelectList IssueToBranchList { get; set; }

        public List<StockTransferIssueChildModel> StockTransferIssueChildModel { get; set; }

    }
    public partial class StockTransferIssueChildModel
    {
        public long StockTransferRequestChildId { get; set; }
        public string RawMaterial { get; set; }
        public long RitemId { get; set; }
        public string RitemRemark { get; set; }
        public double RequestQty { get; set; }
        public string Unit { get; set; }
        public double IssueQty { get; set; }
        public string RMRemark { get; set; }
        public long RackId { get; set; }
        public long SupplierId { get; set; }
        public string LotNo { get; set; }

        public double TaxPer { get; set; }
        public string HSNCode { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public string TaxFullName { get; set; }
        public int TaxId { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double AfterTax { get; set; }

    }



    #endregion
}