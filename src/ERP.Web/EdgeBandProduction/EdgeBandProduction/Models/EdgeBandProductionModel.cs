using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.EdgeBandProduction.Models
{
    public class EdgeBandProductionModel
    {
        [Display(Name = "EdgeBand")]
        public long EdgeBandProductId { get; set; }
        public SelectList EdgeBandList { get; set; }
        [Display(Name = "Stock")]
        public int Stock { get; set; }
        [Display(Name = "Number Of Box ")]
        public int NoOfBox { get; set; }
        [Display(Name = "New EdgeBand")]
        public long NewEdgeBandProductId { get; set; }
        public SelectList NewEdgeBandList { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }

    }
}