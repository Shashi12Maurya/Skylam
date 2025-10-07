using ERP.Domain.Entities;
using ERP.Web.Areas.ReceiveOrder.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Kit.Models
{
    public class KitModel
    {
        public long KitChildID { get; set; }
        [Display(Name = "Kit")]
        public long KitMasterID { get; set; }
        [Display(Name = "Item")]
        public long FItemId { set; get; }
        public long ProductId { set; get; }
        
        [Display(Name = "Code")]
        public string KitCode { set; get; }
        [Display(Name = "Qty")]
        public int Qty { set; get; }
        public DateTime EntryDate { set; get; }
        public SelectList ProductList { get; set; }
        public SelectList ChildProductList { get; set; }
        public int EditMode { set; get; }
        public int SNo { get; set; }


        public bool ChkKitdatefrom { get; set; }
        public int ChkKitDateFromInt { get; set; }
        public bool ChkKitdateto { get; set; }
        public int ChkKitDateToInt { get; set; }
        [Display(Name = "Kit Date From")]
        public DateTime KitdateFrom { set; get; }
        [Display(Name = "Kit Date To")]
        public DateTime KitDateTo { set; get; }
        [Display(Name = "Name")]
        public string KitName { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public List<KitChildModel> KitChildModel { get; set; }
        public string Remark { get; set; }
        public SelectList KitList { get; set; }
        [Display(Name = "Kit PRD Date")]
        public DateTime DailyKitPRDDate { get; set; }
        [Display(Name = "No Of Kit")]
        public long NoOfKit { get; set; }
        public int UseQty { get; set; }
        public List<ViewKitDetailsList> ViewKitDetailsList { get; set; }
        public long DailyKitPRDMasterID { get; set; }
    }
    public class KitChildModel
    {
        public long KitChildID { get; set; }
        public long KitMasterID { get; set; }
        [Display(Name = "Item")]
        public long ProductId { set; get; }
        public string Name { get; set; }
        public int Qty { set; get; }
        public int SNo { get; set; }
        public int UseQty { get; set; }
        public long DailyKitPRDMasterID { get; set; }

    }
}