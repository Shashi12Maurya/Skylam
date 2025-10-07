using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductCategory.Models
{
    public class ProductAgeingModel
    {
        [Display(Name ="Code" )]
        public string Code { get; set; }
        [Display(Name = "Product")]
        public long FitemId { get; set; }
        public int Quantity { get; set; }
        [Display(Name = "Date")]
        public DateTime ProductOpStockEntryDate { get; set; }
        [Display(Name = "Batch No")]
        public string BatchNo { get; set; }
        [Display(Name = "Voucher NO")]
        public string VoucherNO { get; set; }
        [Display(Name = "No Of Days")]
        public int DaysSinceEntry { get; set; }
        public SelectList ProductList { get; set; }
    }
}