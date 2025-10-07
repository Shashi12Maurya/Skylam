using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Label.Models
{
    public class LabelModel
    {
        public int LabelId { get; set; }
        [Display(Name = "Label Name")]
        public string LabelName { get; set; }
        [Display(Name = "Description")]
        public string LabelDesc { get; set; }
        public long BuyerId { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }

        public SelectList BuyerList { set; get; }
    }
}