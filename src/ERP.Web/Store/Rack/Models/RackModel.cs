using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Rack.Models
{
    public class RackModel
    {
        public long RackId { get; set; }
        [Display(Name = "Rack Number")]
        public string RackNo { get; set; }
        [Display(Name = "Rack Serial No")]
        public long RackSNo { get; set; }
        [Display(Name = "Line No")]
        public string LineNo { get; set; }
        [Display(Name = "Line Code")]
        public string LineCode { get; set; }
        [Display(Name = "Line Serial No")]
        public long LineSNo { get; set; }
        [Display(Name = "Location Remark")]
        public string Remark { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }

        [Display(Name = "Store Name")]
        public long StoreId { get; set; }
        public SelectList StoreList { set; get; }

        public string StoreName { get; set; }

        public SelectList RMCategoryList { set; get; }
    }
}