
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.MasterCodeRM.Models
{
    public class MasterCodeRMModel
    {
        [Display(Name = "Master Code")]
        public string MasterCode { get; set; }
        public int EditMode { set; get; }
        public long MasterCodeRMId { get; set; }
        public SelectList ItemCodeList { set; get; }
        public int ItemCode { get; set; }
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }

        public SelectList RawMaterialList { get; set; }

    }
}