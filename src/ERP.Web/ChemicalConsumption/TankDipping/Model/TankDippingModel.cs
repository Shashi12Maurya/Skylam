using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas
{
    public class TankDippingModel
    {
        public long TankDippingId { get; set; }
		
		[Display(Name = "Batch")]
        public int CompositionTypeId { get; set; }
        public string CompositionType { get; set; }
        public SelectList CompositionTypeList { get; set; }
        [Display(Name = "Date")]
        public DateTime TankDippingDate { get; set; }
        public DateTime EntryDate { get; set; }        
        public string SessionYear { get; set; }
        public double Opening {  get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }      
    }
}