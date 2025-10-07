using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.HandTag.Models
{
    public class HandTagModel
    {
        public int HandTagID { get; set; }
        public string HandTagName { get; set; }
        public string Description { get; set; }
        public int BuyerId { get; set; }
        public string BuyerName { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }
        public SelectList BuyerList { set; get; }
    }
}