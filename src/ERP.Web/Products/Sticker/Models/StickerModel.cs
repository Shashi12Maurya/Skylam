using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Sticker.Models
{
    public class StickerModel
    {
        public int StickerID { get; set; }
        public string StickerName { get; set; }
        public string Description { get; set; }
        public int BuyerId { get; set; }
        public string BuyerName { get; set; }
        [Display(Name = "Buyer")]
        public string BuyerCode { get; set; }
        public SelectList BuyerList { set; get; }
    }
}