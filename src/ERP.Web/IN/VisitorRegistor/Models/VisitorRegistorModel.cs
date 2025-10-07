using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.VisitorRegistor.Models
{
    public class VisitorRegistorModel
    {
        public long VisitorRegistorId { get; set; }
        [Display(Name = "Visit Date")]
        public DateTime VisitDate { get; set; }
        [Display(Name = "Visitor's Name")]
        public string VisitorsName { get; set; }
        [Display(Name = "From")]
        public string VisitorFrom { get; set; }
        [Display(Name = "Whom To Meet")]
        public string WhomToMeet { get; set; }
        [Display(Name = "Purpose")]
        public string Purpose { get; set; }
        [Display(Name = "Mobile No.")]
        public string MobileNo { get; set; }
        [Display(Name = "InTime")]
        public string InTime { get; set; }
        [Display(Name = "InTime AM/PM")]
        public string InTimeAMPM { get; set; }
        public SelectList InTimeList { set; get; }
        [Display(Name = "OutTime")]
        public string OutTime { get; set; }
        [Display(Name = "OutTime AM/PM")]
        public string OutTimeAMPM { get; set; }
        public SelectList OutTimeList { set; get; }
        [Display(Name = "Remark If Any")]
        public string RemarkIfAny { get; set; }
        [Display(Name = "Photo Path")]
        public string PhotoPath { get; set; }
    }
}