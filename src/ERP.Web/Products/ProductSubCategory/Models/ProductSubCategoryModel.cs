using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductSubCategory.Models
{
    public class ProductSubCategoryModel
    {
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string Description { get; set; }
        public long ProductCategoryID { get; set; }
        public long ProductCategory { get; set; }
        public string ProductShortCode { get; set; }
        public long ProductStartWith { get; set; }
        public long Belongto { get; set; }
        public int CatLevel { get; set; }
        public int Online_Transfer { get; set; }
        [Display(Name = "Image")]
        public string SubCatImagePath { get; set; }

        public SelectList ProductCategoryList { set; get; }
        [Display(Name = "Dispatch With QR")]
        public int DispatchWithQR { get; set; }
        [Display(Name = "QR Prefix")]
        public string QRPrefix { get; set; }
        [Display(Name = "Coupon Value")]
        public string CouponValue { get; set; }

    }
}