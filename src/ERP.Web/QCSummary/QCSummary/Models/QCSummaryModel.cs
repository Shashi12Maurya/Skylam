using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.QCSummary.Models
{
    public class QCSummaryModel
    {
      

        [Display(Name = "Date From")]
        public DateTime QCSummaryDate { set; get; }
        public bool ChkDateFrom { get; set; }

        [Display(Name = "Date To")]
        public DateTime QCSummaryDateTo { set; get; }
        public bool ChkDateTo { get; set; }
        [Display(Name = "Error Code")]
        public long ErrorCodeId { get; set; }
        public string ErrorCode { get; set; }
        public SelectList ErrorCodeList { get; set; }
    }
}