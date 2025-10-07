using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductionScrap.Models
{
    public class ProductionScrapModel
    {

        public long ProductionScrapId { set; get; }
        [Display(Name = "PRD Scrap Date")]
        public DateTime ProductionScrapDate { get; set; }
        [Display(Name = "Shift")]
        public long ShiftId { get; set; }
        [Display(Name = "Weight (Kg)")]
        public double Weight { set; get; }

        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public string UserName { get; set; }
        public string ShiftName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public SelectList RMList { get; set; }
        public SelectList ShiftList { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        public int EditMode { get; set; }
        [Display(Name = "Press/Machine")]
        public long PressMasterId { set; get; }
        public string PressName { set; get; }

        public SelectList PressList { get; set; }

    }
}