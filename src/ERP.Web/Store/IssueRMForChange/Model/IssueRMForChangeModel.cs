using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.IssueRMForChange.Models
{
    public class IssueRMForChangeModel
    {

        public long IssueRMChangeID { get; set; }

        [Display(Name = "Date")]
        public DateTime IssueRMChangeDate { get; set; }

        [Display(Name = "Issue To")]
        public long ContractorID { get; set; }

        public long IssueRMChangeSNo { get; set; }
        [Display(Name = "JobWork No")]
        public string IssueRMChangeNo { get; set; }

        public int AgainstNo { get; set; }
        public long OrderMasterID { get; set; }
        public long FitemId { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID_to { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }

        [Display(Name = "Lot No")]
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }

        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }

        [Display(Name = "RM Sub Category")]
        public long SubCategoryID { get; set; }

        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string SupplierName { get; set; }
        public string RackNo { get; set; }
        [Display(Name = "Rack Location")]
        public string RackLocation { get; set; }
        public string RMName { get; set; }
        [Display(Name = "RM Code")]
        public string RMCode { get; set; }

        public SelectList ContractorList { set; get; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        public SelectList RMList { set; get; }
        public SelectList SupplierList { set; get; }
        public SelectList SupplierList_to { set; get; }
        public SelectList RMList_to { set; get; }
        public SelectList RackNoList { set; get; }
        public SelectList SupplierAddressList { set; get; }
        public SelectList InHouseOutdoorList { set; get; }

        [Display(Name = "Qty On Rack")]
        public double QtyOnRack { get; set; }

        [Display(Name = "Side On Rack")]
        public double SideOnRack { get; set; }
        [Display(Name = "Issue Qty")]
        public double IssueQty { get; set; }
        [Display(Name = "Issue Side")]
        public double Issueside { get; set; }

        [Display(Name = "Issue Qty(SUnit)")]
        public double SQty { get; set; }
        public string SUnit { get; set; }
        public string FUnit { get; set; }
        public double ConversionFactor { get; set; }


        [Display(Name = "Current Stock")]
        public double CurrStock { get; set; }
        public string Comments { get; set; }
        public string CostUnitSName { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public long RItem_Id_For { get; set; }
        public string Remark { get; set; }
        public double RItem_Id_ForQty { get; set; }
        public double RecvQty { get; set; }
        public string RefrenceNo { get; set; }
        public long IssueRMChangeItemID { get; set; }
        [Display(Name = "Address Type")]
        public int SuppAddressId { get; set; }
        [Display(Name = "Job Work Type")]
        public int InHouse_Outdoor { get; set; }
        [Display(Name = "Add in JWOutBal ?")]
        public int IsAddIn_JWOutBal { get; set; }

        [Display(Name = "HSN")]
        public string HSNCode { get; set; }
        [Display(Name = "Tax")]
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
        public string VehicleNo { get; set; }
        public string Transport { get; set; }
        public int TransportId { get; set; }
        public string PlaceofSupply { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }


        public SelectList YesNoList { set; get; }
        public string RTSNo { get; set; }
        public string PONO { get; set; }

        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public List<IssueRMForChangeChildModel> IssueRMForChangeChildModel { get; set; }
        public List<IssueRMForChangeItemModel> IssueRMForChangeItemModel { get; set; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public SelectList BranchList { get; set; }
        public string SFG { get; set; }
        public List<IssueRMForChangeMasterModel> IssueRMForChangeMasterModel { get; set; }
    }

    public partial class IssueRMForChangeChildModel
    {
        public long IssueRMChangeChildID { get; set; }
        public long IssueRMChangeID { get; set; }
        public long RItem_Id { get; set; }

        public long RackId { get; set; }
        public long SupplierId { get; set; }
        public int Side { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public string Comments { get; set; }
        public int IsAddIn_JWOutBal { get; set; }
        public string HSNCode { get; set; }
        public string TaxFullName { get; set; }
        public string LotNo { get; set; }

        public int TaxId { get; set; }
        public double TaxPer { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double AfterTax { get; set; }
        public double IssueQty { get; set; }
        public double SQty { get; set; }
        public string USName { get; set; }
        public string SupplierName { get; set; }
        public string RackNo { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double BalanceQtyF { get; set; }
        public double BalanceQtyS { get; set; }
        public string SUnit { get; set; }
        public string BranchName { get; set; }
        public double BalanceAmountF { get; set; }
        public double BalanceAmountS { get; set; }
        public double IssueAmount { get; set; }
        public double SAmount { get; set; }
        public string IssueRMChangeNo { get; set; }

        public string Title { get; set; }

        public DateTime IssueRMChangeDate { get; set; }

    }

    public partial class IssueRMForChangeItemModel
    {
        public long IssueRMChangeItemID { get; set; }
        public long IssueRMChangeID { get; set; }
        public long RItem_Id { get; set; }
        public double JWQty { get; set; }
        public int SNo { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }

        public string BranchName { get; set; }
        public string IssueRMChangeNo { get; set; }
        public DateTime IssueRMChangeDate { get; set; }
        public string SupplierName { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string USName { get; set; }
        public string Remark { get; set; }
        public double Balance { get; set; }
    }

    public partial class IssueRMForChangeMasterModel
    {
        public long IssueRMChangeID { get; set; }
        public string BranchName { get; set; }
        public string IssueRMChangeNo { get; set; }
        public DateTime IssueRMChangeDate { get; set; }
        public string SupplierName { get; set; }


    }
}