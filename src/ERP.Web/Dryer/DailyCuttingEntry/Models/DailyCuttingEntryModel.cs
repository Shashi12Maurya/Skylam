using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web
{
    public partial class DailyCuttingEntryModel
    {
        public long DailyCuttingEntryMasterId { get; set; }
        [Display(Name = "Kraft Plan No")]
        public long KraftPaperCuttingPlanMasterId { get; set; }
        [Display(Name = "Cutting Date")]
        public DateTime DailyCuttingEntryDate { get; set; }
        [Display(Name = "Shift")]
        public int ShiftId { get; set; }
        public string Remark { get; set; }
        [Display(Name = "Cutting  Entry No")]
        public string CuttingEntryNo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
    public List<DailyCuttingEntryChildModel> DailyCuttingEntryChildModel { get; set; }
               
        public int EditMode { set; get; }
        public SelectList ShiftList { get; set; }
		[Display(Name = "Kraft Plan No")]
		public string KraftPaperCuttingPlanNo {  get; set; }
		public int SNo { get; set; }
		public bool ChkDailyCuttingEntryDateFrom { get; set; }
		public int ChkDailyCuttingEntryDateFromInt { get; set; }
		[Display(Name = "Date From")]
		public DateTime DailyCuttingEntryDateFrom { set; get; }
		//Search Date To
		public bool ChkDailyCuttingEntryDateTo { get; set; }
		public int ChkDailyCuttingEntryDateToInt { get; set; }
		[Display(Name = "Date To")]
		public DateTime DailyCuttingEntryDateTo { set; get; }
        public SelectList KraftPaperCuttingPlanNoList { get; set; }
        public List<ViewDailyCuttingPlanList> ViewDailyCuttingPlanList { get; set; }
        public List<ViewKraftPaperCuttingChild> ViewKraftPaperCuttingChild { get; set; }
        [Display(Name = "Kraft Paper ")]
        public long KraftPaperId { get; set; }
        [Display(Name = "Batch No")]
        public string RoleBatchNo { get; set; }

        public SelectList KraftPaperList { set; get; }

    }
}