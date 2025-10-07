using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Brand.Models
{
    public class BrandModel
    {
        public int BrandId { get; set; }
        [Display(Name = "Brand Name")]
        public string BrandName { get; set; }
        [Display(Name = "Description")]
        public string BrandDesc { get; set; }
        public long BuyerId { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }

        public SelectList BuyerList { set; get; }
    }
}