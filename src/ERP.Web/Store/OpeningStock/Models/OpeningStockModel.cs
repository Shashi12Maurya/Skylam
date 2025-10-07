using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.OpeningStock.Models
{
    public class OpeningStockModel
    {
        public long OpeningStockID { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }

        [Display(Name = "Rack Number")]
        public long RackID { get; set; }

        [Display(Name = "Opening Stock")]
        public double OpeningStockQty { get; set; }
        public string OpeningStockQtyUnit { get; set; }

        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }

        //[Display(Name = "RM Category")]
        //public long CategoryID { get; set; }
        //public string CategoryName { get; set; }
        //public SelectList RMCategoryList { set; get; }

        //[Display(Name = "RM Sub Category")]
        //public long SubCategoryID { get; set; }
        //public string SubCategoryName { get; set; }
        //public SelectList RMSubCategoryList { set; get; }

        public string RMName { get; set; }
        public SelectList RMList { set; get; }

        public string SupplierName { get; set; }
        public SelectList SupplierList { set; get; }

        public string RackNo { get; set; }
        public SelectList RackNoList { set; get; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Qty(Side/Roll)")]
        public double Side { get; set; }

        [Display(Name = "Batch/LotNo")]
        public string LotNo { get; set; }
        public int IsBatchOfRM { set; get; }
        public double Rate { set; get; }
        public double Amount { set; get; }

        [Display(Name = "Store")]
        public long StoreId { set; get; }
        public string StoreName { set; get; }
        public SelectList StoreNameList { set; get; }

        [Display(Name = "Conversion Factor")]
        public double ConversionFactor { set; get; }
        [Display(Name = "Supplier Rate")]
        public double SupplierRate { set; get; }

        [Display(Name = "PUnit")]
        public string PUnit { get; set; }
        [Display(Name = "Opening Date")]
        public DateTime OpeningStockEntryDate { get; set; }

    }
}