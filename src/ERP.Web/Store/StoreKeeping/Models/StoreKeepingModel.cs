using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.StoreKeeping.Models
{
    public class StoreKeepingModel
    {
        //Storekeeping Master
        public long StoreKeepingID { get; set; }
        [Display(Name = "GRN No.")]
        public long GRNID { get; set; }

        [Display(Name = "Keeping No.")]
        public string StoreKeepingNO { get; set; }

        [Display(Name = "Store Keeping Dt.")]
        public DateTime StoreKeepingDate { get; set; }

        [Display(Name = "Store Keeping BY")]
        public string StoreKeepingBY { get; set; }
        public string Remark { get; set; }
        public long StoreKeepingSerial { get; set; }
        public int ReadForReserve { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        [Display(Name = "User Name")]
        public int UserID { get; set; }
        public double SKTotalQty { get; set; }
        //storekeeping child
        public long GRNChildID { get; set; }
        [Display(Name = "Rack No.")]
        public long RackID { get; set; }
        [Display(Name = "StoreKeeping Qty")]
        public double StoreKeepingQty { get; set; }

        //Supplier
        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }
        [Display(Name = "Supplier")]
        public string SupplierName { get; set; }

        //Raw Material
        [Display(Name = "RM")]
        public long RItem_Id { get; set; }
        [Display(Name = "Raw Material")]
        public string RawMaterial { get; set; }
        [Display(Name = "RM Code")]
        public string Code { get; set; }
        //grn qty and po unit
        public string QtyUnit { get; set; }
        public double Qty { get; set; }
        public string Unit { get; set; }
        public double GRNTotalQty { get; set; }
        public SelectList GRNNoList { set; get; }
        public SelectList RackNoList { set; get; }
        public long StoreId { get; set; }
        public string LotNo { get; set; }
        public SelectList StoreList { set; get; }

        public int EditMode { set; get; }
        public List<StoreKeepingChildModel> StoreKeepingChildModel { get; set; }
        [Display(Name = "Month")]
        public int MonthId { get; set; }
        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList SupplierList { set; get; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }
        [Display(Name = "Qty(Side/Roll)")]
        public double StoreKeepingSide { get; set; }
        public double Side { get; set; }
        public double TotalQtySideRoll { get; set; }
        [Display(Name = "PO No.")]
        public string PONO { get; set; }
        [Display(Name = "RM Name")]
        public string RMName { get; set; }
        public SelectList RMList { get; set; }
        [Display(Name = "GRN No.")]
        public string GRNNO { get; set; }
        [Display(Name = "Rack No.")]
        public string RackNo { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }

        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }
        [Display(Name = "Total Qty(S.Unit)")]
        public double TotalQtySUnit { get; set; }
        [Display(Name = "Total Qty(Side)")]
        public int TotalQtySide { get; set; }
        [Display(Name = "Total Amount")]
        public double TotalAmount { get; set; }
        public double TotalAmtAfterTax { get; set; }

        public double TotalCGSTAmt { get; set; }
        public double TotalSGSTAmt { get; set; }
        public double TotalIGSTAmt { get; set; }
        public double TotalTaxAmt { get; set; }

        [Display(Name = "RTS NO")]
        public string RTSGRNNo { get; set; }

        [Display(Name = "RTS Date")]
        public DateTime RTSGRNDate { get; set; }

        [Display(Name = "Bill No")]
        public string BillNo { get; set; }

        [Display(Name = "Challan No")]
        public string ChallanNo { get; set; }
        public string GRNType { get; set; }
        public SelectList UserList { set; get; }

        [Display(Name = "User Name")]
        public string UserName { get; set; }
        public string ReceiveBranch { get; set; }
        public List<ViewGRNForStoreKeeping> ViewGRNForStoreKeeping { get; set; }

        [Display(Name = "Sub Category")]
        public long RMSubCategoryID { set; get; }
        [Display(Name = "RM Category")]
        public long CategoryID { set; get; }
        public SelectList RMCategoryList { set; get; }
        public SelectList RMSubCategoryList { set; get; }
    }
}