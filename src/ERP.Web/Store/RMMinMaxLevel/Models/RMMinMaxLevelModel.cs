using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.RMMinMaxLevel.Models
{
    public class RMMinMaxLevelModel
    {
        [Display(Name = "Consumption Days")]
        public int RMConsumptionDays { get; set; }
        [Display(Name = "Min Days")]
        public int MinDays { get; set; }
        [Display(Name = "Max Days")]
        public int MaxDays { get; set; }
        [Display(Name = "Category")]
        public long CategoryID { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryID { get; set; }
        public SelectList RMCategoryList { get; set; }
        public SelectList RMSubCategoryList { get; set; }
    }
}