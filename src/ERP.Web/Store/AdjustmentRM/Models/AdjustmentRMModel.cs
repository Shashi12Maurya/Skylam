using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.AdjustmentRM.Models
{
    public class AdjustmentRMModel
    {
        public long AdjustmentRMStockID { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }

        [Display(Name = "Stock OnRack")]
        public String StockOnRack { get; set; }

        [Display(Name = "Current Stock")]
        public String CurrentStock { get; set; }

        [Display(Name = "Quantity")]
        public double Quantity { get; set; }

        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public SelectList RMCategoryList { set; get; }

        [Display(Name = "Sub Category")]
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public SelectList RMSubCategoryList { set; get; }

        [Display(Name = "RM Name")]
        public string RMName { get; set; }
        public SelectList RMList { set; get; }

        public string SupplierName { get; set; }
        public SelectList SupplierList { set; get; }

        [Display(Name = "Rack No.")]
        public string RackNo { get; set; }
        public SelectList RackNoList { set; get; }

        [Display(Name = "Stock Type")]
        public int StockType { get; set; }

        public string StockTypeName { get; set; }
        public SelectList StockTypeList { set; get; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Remark")]
        public string Remark { get; set; }
        public DateTime AdjustmentDate { get; set; }

        [Display(Name = "Lot No.")]
        public int LotId { get; set; }
        [Display(Name = "Lot No.")]
        public string LotNo { get; set; }
        public SelectList LotNoList { get; set; }

        [Display(Name = "Month")]
        public int MonthId { get; set; }

        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }

        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }

        [Display(Name = "Year")]
        public int YearName { get; set; }
        public SelectList MonthList { get; set; }
        public SelectList YearList { get; set; }
        public SelectList SessionList { get; set; }

        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }


        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }

        [Display(Name = "Branch")]
        public long  BranchId { get; set; }

        public string BranchName { get; set; }
        public SelectList BranchList { set; get; }
    }
}