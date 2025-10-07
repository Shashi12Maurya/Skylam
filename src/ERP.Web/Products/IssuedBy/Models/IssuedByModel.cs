using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.IssuedBy.Models
{
    public class IssuedByModel
    {
        public int IssuedById { get; set; }
        [Display(Name = "IssuedBy Name")]
        public string IssuedByName { get; set; }
        [Display(Name = "Description")]
        public string IssuedByDesc { get; set; }
        public long BuyerId { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }

        public SelectList BuyerList { set; get; }
    }
}