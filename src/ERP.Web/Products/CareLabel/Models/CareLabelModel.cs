using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.CareLabel.Models
{
    public class CareLabelModel
    {
        public int CareLabelID { get; set; }
        public string CareLabelLName { get; set; }
        public string Description { get; set; }
        public int BuyerId { get; set; }
        public string BuyerName { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }
        public SelectList BuyerList { set; get; }
        public string PhotoPath { get; set; }
    }
}