using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace  ERP.Web.POTransit.POTracking.Models
{
    public class POTrackingModel
    {
        public long POTrackingId { get; set; }
        [Display(Name = "Supplier")]
        public long SupplierId { get; set; }
        public SelectList SupplierList { set; get; }
        [Display(Name = "PO")]
        public long POId { get; set; }
        public SelectList POList { set; get; }
        [Display(Name = "PO Transit Tag")]
        public int POTransitTagId { get; set; }
        public SelectList POTransitTagList { set; get; }
        [Display(Name = "PO Tracking Date")]
        public DateTime POTrackingDate { get; set; }
        public string Remark { get; set; }
        public DateTime EntryDate { get; set; }

        [Display(Name = "Date From")]
        public DateTime DateFrom { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }

        [Display(Name = "Date To")]
        public DateTime DateTo { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
    }
}