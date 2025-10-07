using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Heel.Models
{
    public class HeelModel
    {
        [Display(Name = "Heel")]
        public int HeelId { get; set; }
        [Display(Name = "Heel")]
        public string HeelName { get; set; }
        [Display(Name = "Description")]
        public string HeelDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}