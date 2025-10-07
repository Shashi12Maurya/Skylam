using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.GRN.Models
{
    public class GRNModel
    {
        public long GRNID { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }
        public string SupplierName { get; set; }
        [Display(Name = "PO No.")]
        public long POID { get; set; }
        [Display(Name = "GRN No.")]
        public string GRNNO { get; set; }
        [Display(Name = "GRN Date")]
        public DateTime GRNDate { get; set; }
        [Display(Name = "Bill No.")]
        public string BillNo { get; set; }
        [Display(Name = "Challan No.")]
        public string ChallanNo { get; set; }
        [Display(Name = "Vehicle No.")]
        public string VehicleNo { get; set; }
        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }
        [Display(Name = "GRN Remark")]
        public string Remark { get; set; }
        public long GRNSerial { get; set; }

        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }
        [Display(Name = "Total Qty(S.Unit)")]
        public double TotalQtySUnit { get; set; }
        [Display(Name = "Total Qty(Side)")]
        public int TotalQtySide { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        public int StoreID { get; set; }
        public int POManual { get; set; }
        public int Verify { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        [Display(Name = "User Name")]
        public int UserID { get; set; }
        public SelectList UserList { get; set; }
        public string UserName { get; set; }
        public double GRNQty { get; set; }
        public double GRNQtySuppUnit { get; set; }
        public int GRNQtySide { get; set; }
        public string CostUnit { set; get; }
        public string SuppUnit { set; get; }
        public double ConversionFactor { set; get; }

        [Display(Name = "Batch/Lot No.")]
        public string LotNo { get; set; }
        [Display(Name = "Raw Material")]
        public String RawMaterial { set; get; }
        [Display(Name = "PO Qty")]
        public double POQty { set; get; }
        [Display(Name = "PO Qty")]
        public string POQtyWithUnit { set; get; }
        public double ReceivedGRNQty { set; get; }
        public string ReceivedGRNQtyWithUnit { set; get; }
        public double Balance { set; get; }
        public string BalanceWithUnit { set; get; }
        public string Unit { set; get; }
        public double Rate { set; get; }
        public double Amount { set; get; }
        public long POChildID { set; get; }

        [Display(Name = "Freight Tax Per")]
        public double FreightTaxPer { get; set; }

        [Display(Name = "AfterTaxFreightAmt")]
        public double AfterTaxFreightAmt { get; set; }

        public List<GRNChildModel> GRNChildModel { get; set; }
        public List<GRNJWRMComsumptionModel> GRNJWRMComsumptionModel { get; set; }
        public SelectList SupplierList { set; get; }
        public SelectList PONoList { set; get; }
        public int EditMode { set; get; }
        public List<GRNFileModel> GRNFileModel { get; set; }
        public string FileUploadMessage { get; set; }
        public string FilepAth { set; get; }
        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }
        [Display(Name = "PO No.")]
        public string PONO { get; set; }
        [Display(Name = "RM Name")]
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public bool ChkGRNDateFrom { get; set; }
        public int ChkGRNDateFromInt { get; set; }
        public bool ChkGRNDateTo { get; set; }
        public int ChkGRNDateIntTo { get; set; }
        [Display(Name = "GRN Date From")]
        public DateTime GRNDateFrom { set; get; }
        [Display(Name = "GRN Date To")]
        public DateTime GRNDateTo { set; get; }
        [Display(Name = "Reference Number")]
        public string ReferenceNumber { get; set; }
        public int IsBatchOfRM { set; get; }
        [Display(Name = "Freight Amount")]
        public double FreightAmount { get; set; }
        [Display(Name = "Other Amount")]
        public double OtherAmoumt { get; set; }
        [Display(Name = "Grand Total")]
        public double GrandTotal { get; set; }
        [Display(Name = "Sub Category")]
        public int RMSubCategoryID { set; get; }
        [Display(Name = "RM Category")]
        public int RMCategoryID { set; get; }
        [Display(Name = "Raw Material")]
        public long RItem_Id { set; get; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }
        [Display(Name = "Raw SubCategory")]
        public String RawSubCategory { set; get; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        public SelectList BranchList { set; get; }
        [Display(Name = "Document Type")]
        public int DocumentTypeId { set; get; }
        public SelectList DocumentTypeList { set; get; }
        [Display(Name = "Shop Details")]
        public string ShopDetails { get; set; }
        [Display(Name = "Bill Date")]
        public DateTime BillDate { get; set; }
        [Display(Name = "Challan Date")]
        public DateTime ChallanDate { get; set; }
        public DateTime CurrentDate { get; set; }
        public double FUnitRate { get; set; }
        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double TotalCGSTAmt { get; set; }
        public double TotalSGSTAmt { get; set; }
        public double TotalIGSTAmt { get; set; }
        public double TotalTaxAmt { get; set; }
        public double TotalAmtAfterTax { get; set; }

        [Display(Name = "JW No.")]
        public long IssueRMChangeID { get; set; }
        public SelectList JWNoList { get; set; }
        public int PO_JobWork { get; set; }
        public string PO_JW_Number { get; set; }
        public SelectList GRNTypeList { get; set; }
        public int SupplierStateId { get; set; }
        public int BranchStateId { get; set; }
        public SelectList TaxList { set; get; }

        [Display(Name = "STI No.")]
        public long StockTransferIssueId { get; set; }
        public SelectList StockTransferIssueNoList { get; set; }//STIQtyWithUnit STIChildID STINO
        public long STIChildID { get; set; }
        public string STIQtyWithUnit { get; set; }
        public string STINO { get; set; }
        public long SourceBranchId { get; set; }
        public long GRNTypeId { get; set; }
        [Display(Name = "Currency")]
        public int SupplierCurrencyId { get; set; }
        public string SupplierCurrency { set; get; }
        [Display(Name = "Conversion Rate")]
        public double RSConversion { get; set; }
        public double PORate { get; set; }
        public long GRNChildID { get; set; }
        public int CancelStatus { get; set; }
       // public string BillValue { get; set; }
        public string File { set; get; }
        public long GRNBillID { get; set; }
        public double BillValue { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        public string SuppCode { get; set; }
        [Display(Name = "PO Child Remark")]
        public string RDesc { get; set; }
        #region GRNAPproval
        public int GRNApprovalStatus { get; set; }
        public long GRNApprovalById { get; set; }
        public DateTime GRNApprovalDate { get; set; }
        [Display(Name = "Approval Status")]
        public long GRNApprovel { get; set; }
        public SelectList GRNApprovedStatusList { set; get; }
        #endregion

    }

    public partial class GRNChildModel
    {
        public long GRNChildID { get; set; }
        public long GRNID { get; set; }
        public long POChildID { get; set; }
        public double GRNQty { get; set; }
        public string LotNo { get; set; }
        public double GRNQtySuppUnit { get; set; }
        public int GRNQtySide { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public String RMSubCategory { set; get; }
        public String RMCategory { set; get; }
        public string Unit { get; set; }
        public long RItem_Id { set; get; }
        public string DocumentTypeName { get; set; }
        public int DocumentTypeId { set; get; }
        public double FUnitRate { get; set; }
        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public int PO_JobWork { get; set; }
        public string PO_JW_Number { get; set; }

        [Display(Name = "PO No.")]
        public string PONO { get; set; }

        [Display(Name = "RM Name")]
        public string RMName { get; set; }
        public string CostUnit { set; get; }
        public string SuppUnit { set; get; }
        public double ConversionFactor { set; get; }
        public int IsBatchOfRM { set; get; }

        [Display(Name = "PO Qty")]
        public double POQty { set; get; }
        [Display(Name = "PO Qty")]
        public string POQtyWithUnit { set; get; }
        public double ReceivedGRNQty { set; get; }
        public string ReceivedGRNQtyWithUnit { set; get; }
        public double Balance { set; get; }
        public string BalanceWithUnit { set; get; }
        public String RawMaterial { set; get; }
        public long SupplierID { get; set; }
        public double PORate { set; get; }
        public long GRNBillChildID { get; set; }
        public long GRNBillID { get; set; }
        public string GRNNO { get; set; }
        public DateTime GRNDate { get; set; }
        public string ChallanNo { get; set; }
        public DateTime ChallanDate { get; set; }
        public bool Selected { get; set; }
    }
    public class JWIssueRMModel // same as [ViewIssueRMForChange]
    {
        public long IssueRMChangeID { get; set; }
        public System.DateTime IssueRMChangeDate { get; set; }
        public long IssueRMChangeSNo { get; set; }
        public string IssueRMChangeNo { get; set; }
        public long RItem_Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int Side { get; set; }
        public string USName { get; set; }
        public long IssueRMChangeChildID { get; set; }
        public double IssueQty { get; set; }
        public string IssueQtyWithUnit { get; set; }
        public double SQty { get; set; }
        public string SQtyWithUnit { get; set; }
        public string SUnit { get; set; }
        public double ConsumeQtyF { get; set; }
        public string ConsumeWithUnitF { get; set; }
        public double ConsumeQtyS { get; set; }
        public string ConsumeWithUnitS { get; set; }
        public double BalanceQtyF { get; set; }
        public string BalanceWithUnitF { get; set; }
        public double BalanceQtyS { get; set; }
        public string BalanceWithUnitS { get; set; }
    }

    public partial class GRNJWRMComsumptionModel
    {
        public long GRNID { get; set; }
        public long IssueRMChangeChildID { get; set; }
        public long RItem_Id { get; set; }
        public double ConsumeQtyFUnit { get; set; }
        public double ConsumeQtySUnit { get; set; }
    }
}