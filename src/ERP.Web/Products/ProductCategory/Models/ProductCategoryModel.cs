using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductCategory.Models
{
    public class ProductCategoryModel
    {
        public long ProductCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductShortCode { get; set; }
        public long ProductStartWith { get; set; }
        public string Description { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { get; set; }
        [Display(Name = "Background Image")]
        public string BackgroundImagePath { get; set; }
        [Display(Name = "Category Image")]
        public string CategoryImagePath { get; set; }
        [Display(Name = "Catalogue PDF")]
        public string PDFCatelogPath { get; set; }
        [Display(Name = "Display Position")]
        public int Position { get; set; }
        [Display(Name = "Catelog Status")]
        public int PDFCatelogStatus { get; set; }
        public int Active { get; set; }
        [Display(Name = "Show In Menu")]
        public int ShowInMenu { get; set; }
        public int Online_Transfer { get; set; }

        public SelectList PositionList { get; set; }
        public SelectList PDFCatelogStatusList { get; set; }
        public SelectList ActiveList { get; set; }
        public SelectList ShowInMeneList { get; set; }

        public bool EditMode { set; get; }
        [Display(Name = "Is Promotional Item")]
        public int IsPromotionalItem { get; set; }
    }
}