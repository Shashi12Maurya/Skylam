using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace ERP.Web.Areas.KraftPaperCuttingPlan.Models
{
    public class KraftPaperCuttingPlanModel
    {


        public long KraftPaperCuttingPlanChildId { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        [Display(Name = "Plan No")]
        public string KraftPaperCuttingPlanNo { get; set; }
        [Display(Name = "Kraft Paper ")]
        public long KraftPaperId { get; set; }
        [Display(Name = "Shift")]
        public int ShiftId { get; set; }
        [Display(Name = "No Of Role")]
        public int NoOfRole { get; set; }
        public SelectList ShiftList { get; set; }
        public SelectList KraftPaperList { set; get; }
      
        [Display(Name = " Plan Date")]
        public DateTime KraftPaperCuttingPlanDate { get; set; }
        [Display(Name = " Plan For  Date")]
        public DateTime KraftPaperCuttingPlanForDate { get; set; }
    
        public string Remark { get; set; }
        [Display(Name = "User")]
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }

        public List<KraftPaperCuttingPlanChildModel> KraftPaperCuttingPlanChildModel { get; set; }
        public int EditMode { set; get; }
        public int SNo { get; set; }
        public bool ChkKraftPaperCuttingPlanDateFrom { get; set; }
        public int ChkKraftPaperCuttingPlanDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime KraftPaperCuttingPlanDateFrom { set; get; }
        //Search Date To
        public bool ChkKraftPaperCuttingPlanDateTo { get; set; }
        public int ChkKraftPaperCuttingPlanDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime KraftPaperCuttingPlanDateTo { set; get; }
        public List<ViewKraftPaperCuttingPlanDetails> ViewKraftPaperCuttingPlanDetails { get; set; }
        [Display(Name = "Dryer")]
        public int DryerTypeId { get; set; }
        public SelectList DryerTypeList { get; set; }

    }

}