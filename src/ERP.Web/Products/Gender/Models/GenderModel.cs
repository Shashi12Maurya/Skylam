using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Gender.Models
{
    public class GenderModel
    {
        [Display(Name = "Gender")]
        public int GenderId { get; set; }
        [Display(Name = "Gender")]
        public string GenderName { get; set; }
        [Display(Name = "Description")]
        public string GenderDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}