using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.RMSale.Models
{
    public class RMSaleModel
    {
        public long RMSaleMasterId { get; set; }
        public long RMSaleSNo { get; set; }
        [Display(Name = "RM Sale No.")]
        public string RMSaleNo { get; set; }
        [Display(Name = "RM Sale Dt.")]
        public DateTime RMSaleDate { get; set; }
        [Display(Name = "Branch")]
        public long BranchId { get; set; }
        public SelectList BranchList { set; get; }
        public int BranchStateId { get; set; }
        [Display(Name = "Branch State")]
        public string BranchState { get; set; }

        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { set; get; }
        public int BuyerStateId { get; set; }
        [Display(Name = "Buyer State")]
        public string BuyerState { get; set; }

        [Display(Name = "RM")]
        public long RItemId { get; set; }
        public SelectList RMList { set; get; }
        [Display(Name = "Raw Material")]
        public string RawMaterial { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { set; get; }

        [Display(Name = "Rack")]
        public long RackId { get; set; }
        public SelectList RackList { set; get; }

        [Display(Name = "Lot No")]
        public int LotId { get; set; }

        [Display(Name = "Lot No")]
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }
        [Display(Name = "Current Stock")]
        public double CurrentStock { get; set; }
        public double Rate { get; set; }

        [Display(Name = "Qty.")]
        public double RMSaleQty { set; get; }
        public double Amount { get; set; }

        [Display(Name = "HSN")]
        public string HSNCode { get; set; }
        public string TaxFullName { get; set; }
        public double TaxPer { get; set; }
        public double IGSTPer { get; set; }
        public double CGSTPer { get; set; }
        public double SGSTPer { get; set; }
        [Display(Name = "Tax")]
        public int TaxId { get; set; }
        public SelectList TaxList { get; set; }
        public double SGSTAmt { get; set; }
        public double CGSTAmt { get; set; }
        public double IGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public string Amtwords { get; set; }
        public double RMTotal { get; set; } 
        public double TaxAmount { get; set; } 
        public double TotalAmtAfterTax { get; set; }
        public double SH { get; set; }
        public double NetAmount { get; set; }
        public int EditMode { get; set; }
        public List<RMSaleChildModel> RMSaleChildModel { get; set; }
        //
        public int ChkRMSaleDateFromInt { get; set; }
        public bool ChkRMSaleDateFrom { get; set; }
        [Display(Name = "Date From")]
        public DateTime RMSaleDateFrom { set; get; }

        public int ChkRMSaleDateToInt { get; set; }
        public bool ChkRMSaleDateTo { get; set; }
        [Display(Name = "Date To")]
        public DateTime RMSaleDateTo { set; get; }


        [Display(Name = "RM Category")]
        public int Cat_Id { set; get; }

        [Display(Name = "RM SubCat")]
        public int Subcat_Id { set; get; }


        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
        [Display(Name = "Unit")]
        public int UnitId { set; get; }
        public SelectList UnitList { get; set; }

        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }

    }
}