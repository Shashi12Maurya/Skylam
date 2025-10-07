using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml.Linq;

namespace ERP.Web.Areas.Models
{
    public class BatchConsumptionModel
    {
        #region 
        public bool ChkDateFrom { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateFromInt { get; set; }
        

        [Display(Name = "Btach Date")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
     
    }
    #endregion
}
