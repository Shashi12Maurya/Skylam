using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Construction.Models
{
    public class ConstructionModel
    {
        [Display(Name = "Construction")]
        public int ConstrnId { get; set; }
        [Display(Name = "Construction")]
        public string ConstrnName { get; set; }
        [Display(Name = "Description")]
        public string ConstrnDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}