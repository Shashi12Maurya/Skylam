using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.ProductGRN.Models
{
    public class ProductGRNModel
    {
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
        public int SupplierStateId { get; set; }
        public int BranchStateId { get; set; }
        public SelectList TaxList { set; get; }

        //Product GRN
        public long ProductGRNId { get; set; }
        public long ProductGRNSNo { get; set; }
        [Display(Name = "GRN No.")]
        public string ProductGRNNo { get; set; }
        [Display(Name = "GRN Date")]
        public DateTime ProductGRNDate { get; set; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        public SelectList BranchList { set; get; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { set; get; }
        [Display(Name = "Product PO No.")]
        public long ProductPOId { get; set; }
        public SelectList ProductPONoList { set; get; }
        [Display(Name = "Bill No.")]
        public string BillNo { get; set; }
        [Display(Name = "Bill Date")]
        public DateTime BillDate { get; set; }
        [Display(Name = "Challan No.")]
        public string ChallanNo { get; set; }
        [Display(Name = "Challan Date")]
        public DateTime ChallanDate { get; set; }
        public DateTime CurrentDate { get; set; }
        [Display(Name = "Reference Number")]
        public string ReferenceNumber { get; set; }

        [Display(Name = "Vehicle No.")]
        public string VehicleNo { get; set; }
        [Display(Name = "Driver Name")]
        public string DriverName { get; set; }
        [Display(Name = "GRN Remark")]
        public string Remark { get; set; }

        public double TotalCGSTAmt { get; set; }
        public double TotalSGSTAmt { get; set; }
        public double TotalIGSTAmt { get; set; }
        public double TotalTaxAmt { get; set; }
        [Display(Name = "Total Qty(S.Unit)")]
        public double TotalQtySUnit { get; set; }
        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }
        [Display(Name = "Total Qty(Side)")]
        public int TotalQtySide { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        public double TotalAmtAfterTax { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public int EditMode { set; get; }
        public List<ProductGRNChildModel> ProductGRNChildModel { get; set; }
        public ViewProductGRNList ViewProductGRNList { get; set; }
        public string ProductCode { get; set; }
        public double ReceivedGRNQty { set; get; }
        public string ProductPOQty { set; get; }
        public double Balance { set; get; }
        public string BalanceWithUnit { set; get; }
        public double Rate { set; get; }
        public double Amount { set; get; }
        public long ProductPOChildId { set; get; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        [Display(Name = "Product PO No.")]
        public string ProductPONo { get; set; }
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }
        public bool ChkGRNDateFrom { get; set; }
        public int ChkGRNDateFromInt { get; set; }
        public bool ChkGRNDateTo { get; set; }
        public int ChkGRNDateIntTo { get; set; }
        [Display(Name = "GRN Date From")]
        public DateTime GRNDateFrom { set; get; }
        [Display(Name = "GRN Date To")]
        public DateTime GRNDateTo { set; get; }
        public double GRNQty { get; set; }
        [Display(Name = "Order No.")]
        public long OrderId { get; set; }
        public SelectList OrderNoList { set; get; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        [Display(Name = "Rack")]
        public long RackID { get; set; }
        public SelectList RackNoList { set; get; }
        public SelectList ProductCodeList { get; set; }
        [Display(Name = "SubCategory")]
        public long FItemSubCategory_ID { set; get; }
        [Display(Name = "Category")]
        public long FItemCategory_ID { set; get; }
        public SelectList FitemCategoryList { set; get; }
        public SelectList FitemSubCategoryList { set; get; }
        public long ProductGRNChildId { get; set; }
        public List<ViewProductOpStockDetails> ViewProductOpStockDetails { get; set; }
    }

    public partial class ProductGRNChildModel
    {
        public long ProductGRNChildId { get; set; }
        public long ProductGRNId { get; set; }
        public long ProductPOChildId { get; set; }
        public long SNo { get; set; }
        public long FItemId { get; set; }
        public double GRNQty { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
    }
}