using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Branch.Models
{
    public class BranchModel
    {
        public long BranchID { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        [Display(Name = "State")]
        public int StateId { get; set; }
        [Display(Name = "City")]
        public int CityId { get; set; }
        public SelectList StateList { set; get; }
        public SelectList CityList { set; get; }
        public string BranchCode { get; set; }
        [Display(Name = "GST No.")]
        public string GSTN { get; set; }
        [Display(Name = "Formerly Knowns")]
        public string FormerlyKnown { get; set; }
    }
}