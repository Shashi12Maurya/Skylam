using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web
{
    public partial class DryerDailyEntryModel
    {
        public long DryerDailyEnteryMasterId { get; set; }
        [Display(Name = "Dryer   Date")]
        public DateTime DryerDailyEnteryDate { get; set; }
        [Display(Name = "Shift")]
        public int ShiftId { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public List<DryerDailyEntryChildModel> DryerDailyEntryChildModel { get; set; }
        public SelectList ItemCodeList { set; get; }        
        public int EditMode { set; get; }
        public SelectList ShiftList { get; set; }
		[Display(Name = "Dryer Entery No")]
		public string DryerEnteryNo {  get; set; }
        [Display(Name = "Master Code")]
        public string MasterCode {  get; set; }
		[Display(Name = "No Of Sheets")]
		public double NoOfSheets { get; set; }
		[Display(Name = "Master Code")]
		public string Master_Code { set; get; }
		public int SNo { get; set; }
		public bool ChkDryerDailyEnteryDateFrom { get; set; }
		public int ChkDryerDailyEnteryDateFromInt { get; set; }
		[Display(Name = "Date From")]
		public DateTime DryerDailyEnteryDateFrom { set; get; }
		//Search Date To
		public bool ChkDryerDailyEnteryDateTo { get; set; }
		public int ChkDryerDailyEnteryDateToInt { get; set; }
		[Display(Name = "Date To")]
		public DateTime DryerDailyEnteryDateTo { set; get; }
		public string Remarks { get; set; }
        public double Qty { get; set; }
        public long OrderID { get; set; }
        public long ItemID { get; set; }
        [Display(Name = "Plan No")]
        public long DryerPlanMasterId { get; set; }
        public SelectList DryerPlanNoList { set; get; }
        [Display(Name = "Dryer Plan No")]
        public string DryerPlanNo { get; set; }
        public long DryerPlanChildId { get; set; }
        public long RackID { get; set; }
        public SelectList RackNoList { set; get; }
        [Display(Name = "Dryer")]
        public int DryerTypeId { get; set; }
        public SelectList DryerTypeList { get; set; }
        public List<ViewDryerPlanForDryerEntryChild> ViewDryerPlanForDryerEntryChild { get; set; }

    }
}