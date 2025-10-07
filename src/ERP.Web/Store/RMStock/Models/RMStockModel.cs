using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.RMStock.Models
{
    public class RMStockModel
    {
        [Display(Name = "RM Category")]
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public SelectList RMCategoryList { set; get; }

        [Display(Name = "RM Sub Category")]
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public SelectList RMSubCategoryList { set; get; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }
        public string RMName { get; set; }

        [Display(Name = "RM Code")]
        public string Code { get; set; }
        public string Title { get; set; }
        public SelectList RMList { set; get; }

        [Display(Name = "Stock")]
        public int StockFilterId { get; set; }
        public SelectList StockFilterList { set; get; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }
        public string SupplierName { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }
        public string RackNo { get; set; }

        [Display(Name = "Qty")]
        public double Qty { get; set; }
        [Display(Name = "Unit")]
        public string Unit { get; set; }
        public string QtyUnit { get; set; }

        [Display(Name = "Date From")]
        public DateTime RMStockDate { set; get; }
        public int ChkRMStockDateInt { get; set; }
        public bool ChkDateFrom { get; set; }

        [Display(Name = "Date To")]
        public DateTime RMStockDateTo { set; get; }
        public int ChkRMStockDateToInt { get; set; }
        public bool ChkDateTo { get; set; }

        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }
        public string Remark { get; set; }

        [Display(Name = "Store")]
        public int StoreId { get; set; }
        public SelectList StoreList { set; get; }

        [Display(Name = "Branch")]
        public int BranchId { get; set; }
        public SelectList BranchList { set; get; }
        public int Days { get; set; }
        public SelectList RackList { get; set; }
        [Display(Name = "Lot No.")]
        public string LotNo { get; set; }
    }
}