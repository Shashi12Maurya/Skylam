
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.RMConsumption.Models
{
    public class RMConsumptionModel
	{
        public double Consumption { get; set; }
        public long RItemID { get; set; }
        public int EditMode { set; get; }
        public long RMCategoryId { get; set; }
        public SelectList RMCategoryList { set; get; }
        public long RMConsumptionId { get; set; }



    }
}