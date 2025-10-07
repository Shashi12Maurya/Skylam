using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleOrder.Models
{
    public class SaleOrderModel
    {
        [Display(Name = "Approved Status")]
        public int OrderApprovedStatusId { get; set; }
        public SelectList OrderApprovedStatusList { get; set; }
        public bool ChkorderApprovedDatefrom { get; set; }
        [Display(Name = "Approved From")]
        public DateTime OrderApprovedDateFrom { get; set; }
        public int ChkOrderApprovedDateFromInt { get; set; }
        public bool ChkorderApprovedDateto { get; set; }
        [Display(Name = "Approved To")]
        public DateTime OrderApprovedDateTo { get; set; }
        public int ChkOrderApprovedDateToInt { get; set; }

        [Display(Name = "Sales Men")]
        public int SalesPersonId { get; set; }
        public SelectList SalesMenList { get; set; }
        [Display(Name = "Order No.")]
        public long OrderMasterID { set; get; }
        public long OrderChildID { set; get; }
        [Display(Name = "Order No.")]
        public string OrderNo { set; get; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Buyer Type")]
        public long BuyerTypeId { get; set; }
        [Display(Name = "Buyer Type")]
        public string BuyerType { get; set; }
        [Display(Name = "Order Date")]
        public DateTime OrderDate { set; get; }
        [Display(Name = "Party Dispatch Date")]
        public DateTime DeliveryDate { get; set; }
        [Display(Name = "Order Remark")]
        public string Remark { get; set; }
        [Display(Name = "Total Qty")]
        public int TotalQty { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        public int CancelStatus { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { set; get; }
        //[Display(Name = "4 Digit Code")]
        [Display(Name = "Product")]
        public long FitemId { get; set; }
        public List<SaleOrderChildModel> SaleOrderChildModel { get; set; }
        public SelectList BuyerList { set; get; }
        public SelectList ProductCategoryList { set; get; }
        public SelectList ProductSubCategoryList { set; get; }
        [Display(Name = "Product")]
        public long MainProductId { set; get; }
        public SelectList MainProductList { set; get; }
        public SelectList ProductCodeList { set; get; }
        [Display(Name = "Category")]
        public long ProductCategoryID { set; get; }
        [Display(Name = "Sub Category")]
        public long ProductSubCategoryID { set; get; }
        [Display(Name = "Sub Category")]
        public int RMSubCategoryID { set; get; }
        [Display(Name = "RM Category")]
        public int RMCategoryID { set; get; }
        public int EditMode { set; get; }

        public string Size { get; set; }
        public int SizeId { get; set; }
        public string Color { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Qty { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        [Display(Name = "Product Code")]
        public string Code { get; set; }

        [Display(Name = "Order Place By")]
        public int IssuedById { get; set; }
        [Display(Name = "Refrence No")]
        public string RefrenceNo { get; set; }
        [Display(Name = "Prod. Dispatch Date")]
        public DateTime MyDeliveryDate { get; set; }
        [Display(Name = "Order Receive Date")]
        public DateTime OrderEntryDate { get; set; }
        [Display(Name = "PRD Approval Date")]
        public DateTime PRDApprovalDate { get; set; }
        [Display(Name = "PRD Start Date")]
        public DateTime PRDStartDate { get; set; }
        [Display(Name = "SH Sample Date")]
        public DateTime ShipmentSampleDate { get; set; }

        public int FobCifID { get; set; }
        [Display(Name = "FOB/CIF")]
        public string FOBCIF { get; set; }

        [Display(Name = "Transport")]
        public int TransportId { get; set; }
        [Display(Name = "Transport Commments")]

        public string TransportCommments { get; set; }
        public SelectList IssuedByList { set; get; }
        public SelectList FOBCIFList { set; get; }
        public SelectList TransportList { set; get; }

        public string PartyCode { set; get; }
        public string Barcode { set; get; }
        public string Logo { set; get; }

        public SelectList PartyList { set; get; }
        public SelectList ProductSizeList { set; get; }
        [Display(Name = "Category")]
        public long FItemCategory_ID { set; get; }
        public string FItemCategory { set; get; }

        [Display(Name = "SubCategory")]
        public long FItemSubCategory_ID { set; get; }
        public string FItemSubCategory { set; get; }
        public SelectList FitemCategoryList { set; get; }
        public SelectList FitemSubCategoryList { set; get; }

        public bool Chkorderdatefrom { get; set; }
        public bool Chkdeliveryate { get; set; }
        public int ChkOrderDateFromInt { get; set; }
        public int ChkDeliveryDateInt { get; set; }
        public bool Chkorderdateto { get; set; }
        public int ChkOrderDateIntto { get; set; }
        [Display(Name = "Order From")]
        public DateTime OrderdateFrom { set; get; }
        [Display(Name = "Order To")]
        public DateTime OrderDateTo { set; get; }
        public bool Chkdeliverydatefrom { get; set; }
        public int ChkDeliveryDateFromInt { get; set; }
        [Display(Name = "Delivery From")]
        public DateTime DeliveryDateFrom { set; get; }
        public bool Chkdeliverydateto { get; set; }
        public int ChkDeliveryDateIntto { get; set; }
        [Display(Name = "Delivery To")]
        public DateTime DeliveryDateTo { set; get; }

        public bool ChkMultipleTransport { get; set; }
        public int MultipleTransport { get; set; }
        public bool ChkMultipleDeliveryDate { get; set; }
        public int MultipleDeliveryDate { get; set; }

        public string OrderChildRemark { get; set; }
        public DateTime ChildDeliveryDate { get; set; }
        public int SNo { get; set; }
        public DateTime ChildMyDeliveryDate { get; set; }

        public bool ChkCancelStatus { get; set; }
        public int ChkCancelStatusInt { get; set; }
        public int IsShoesOrder { get; set; }

        [Display(Name = "Order")]
        public long OrderID { get; set; }
        public SelectList OrderNoList { get; set; }

        [Display(Name = "Close Date")]
        public DateTime CloseDate { set; get; }

        // public SelectList OrderNoList { set; get; }
        [Display(Name = "Close Remark")]
        public string CloseRemark { set; get; }
        public long OrderSheetCloseId { set; get; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public int CloseStatus { get; set; }
        public SelectList OrderCloseStatusList { set; get; }
        public int ReportType { get; set; }
        public long BranchId { get; set; }
        public SelectList BranchList { set; get; }
        //03.09.2024
        [Display(Name = "Buyer Address")]
        public string BuyerAddress { set; get; }
        [Display(Name = "Buyer State")]
        public string BuyerState { set; get; }
        public long BuyerStateId { set; get; }
        [Display(Name = "GST No.")]
        public string GSTN { set; get; }
        [Display(Name = "Consignee")]
        public string Consignee { set; get; }
        [Display(Name = "Voucher No.")]
        public string VoucherNo { set; get; }
        [Display(Name = "Valid UP To")]
        public DateTime ValidUPTo { get; set; }
        [Display(Name = "TYPE")]
        public string Type { set; get; }
        [Display(Name = "Credit Days")]
        public int CreditDays { set; get; }
        [Display(Name = "Terms And Condition")]
        public string TermsAndCondition { get; set; }
        [Display(Name = "Branch State")]
        public string BranchState { set; get; }
        public long BranchStateId { set; get; }
        [Display(Name = "Grade Code")]
        public string GradeCode { get; set; }
        public SelectList GradeCodeList { set; get; }
        [Display(Name = "Disc/Sheet")]
        public double DiscountPerSheet { set; get; }
        public int TaxId { get; set; }
        public SelectList TaxList { set; get; }
        public double TaxPer { get; set; }
        public string Tax { get; set; }

        [Display(Name = "IGST %")]
        public double IGSTPer { get; set; }
        [Display(Name = "IGST")]
        public double IGSTAmt { get; set; }

        [Display(Name = "CGST %")]
        public double CGSTPer { get; set; }
        [Display(Name = "CGST")]
        public double CGSTAmt { get; set; }

        [Display(Name = "SGST %")]
        public double SGSTPer { get; set; }
        [Display(Name = "SGST")]
        public double SGSTAmt { get; set; }
        [Display(Name = "Total IGST")]
        public double TotalIGST { get; set; }
        [Display(Name = "Total CGST")]
        public double TotalCGST { get; set; }
        [Display(Name = "Total SGST")]
        public double TotalSGST { get; set; }
        [Display(Name = "After Tax")]
        public double AmtAfterTax { get; set; }
        [Display(Name = "Total Amount After Tax")]
        public double TotalAmtAfterTax { get; set; }
        public string Amtwords { get; set; }
        [Display(Name = "Freight Tax Per")]
        public double FreightTaxPer { get; set; }
        [Display(Name = "AfterTaxFreightAmt")]
        public double AfterTaxFreightAmt { get; set; }
        public double RMTotal { get; set; }
        public double TaxAmount { get; set; }
        public double SH { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        [Display(Name = "Freight & Insurance")]
        public double Freight { get; set; }
        public int FreightTaxId { get; set; }
        public string ProductStatus { get; set; }
        public bool MainChkTaxExOrIn { get; set; }
        public bool ChkTaxExOrIn { get; set; }
        public string TaxExcludedOrIncluded { get; set; }
        [Display(Name = "Brand")]
        public int BrandId { get; set; }
        public SelectList BrandList { get; set; }

        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        public SelectList ThicknessList { set; get; }
        [Display(Name = "Master Code")]
        public string MasterCode { set; get; }
        public SelectList MasterCodeList { set; get; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { set; get; }
        public string MasterFinish { set; get; }
        public SelectList MasterFinishList { set; get; }
        [Display(Name = "Factory")]
        public long FactoryId { get; set; }
        public SelectList FactoryList { set; get; }
        [Display(Name = "Disc. For All")]
        public int DiscountForAll { set; get; }
        public bool ChkExOrInAllTax { get; set; }
        public int ChkExOrInAllTaxInt { get; set; }

    }
    public class OrderReservationModel
    {
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Order")]
        public long OrderId { set; get; }
        public SelectList BuyerList { set; get; }
        public SelectList OrderNoList { get; set; }        
        public List<OrderReservationChildModel> OrderReservationChildModel { get; set; }

    }
}