using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.Dryer.Models
{
    public class DryerModel
    {
        [Display(Name = "Order No.")]
        public long OrderMasterID { get; set; }
        [Display(Name = "Order No")]
        public string OrderNo { get; set; }
        
        [Display(Name = "Product")]
        public long FitemId { get; set; }
        [Display(Name = "Code")]
        public string Code { get; set; }
        [Display(Name = "Quantity")]
        public int Qty { get; set; }
        [Display(Name = "Master Code")]
        public string MasterCode { get; set; }
        public SelectList BuyerList { set; get; }
        public SelectList OrderNoList { set; get; }
        public SelectList ProductCodeList { set; get; }
        public SelectList ItemCodeList { set; get; }
      
        public int Required {  get; set; }
        //------06-01-25-------//
        public SelectList UserList { set; get; }
        public long DryerPlanMasterId { get; set; }
        [Display(Name = "Dryer Plan Date")]
        public DateTime DryerPlanDate { get; set; }
        [Display(Name = "Shift")]
        public int ShiftId { get; set; }
        public string Remark { get; set; }
        [Display(Name = "User")]
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }

        public List<DryerPlanChildModel> DryerPlanChildModel { get; set; }

       

        public int EditMode { set; get; }
        public SelectList ShiftList { get; set; }
        [Display(Name = "Dryer Plan No")]
        public string DryerPlanNo { get; set; }
       
       
        [Display(Name = "Master Code")]
        public string Master_Code { set; get; }

        public int SNo { get; set; }

        public bool ChkDryerPlanDateFrom { get; set; }
        public int ChkDryerPlanDateFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime DryerPlanDateFrom { set; get; }
        //Search Date To
        public bool ChkDryerPlanDateTo { get; set; }
        public int ChkDryerPlanDateToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime DryerPlanDateTo { set; get; }
        public string Remarks { get; set; }
        public double NoOfSheets { get; set; }
        public long OrderID { get; set; }
        public long ItemID { get; set; }
        public int RCId { get; set; }
        public SelectList RCList { get; set; }
        public List<ViewOrderForDryerPlan> ViewOrderForDryerPlan { get; set; }
        [Display(Name = "Total Qty")]
        public double TotalQty { get; set; }
        [Display(Name = "Dryer")]
        public int DryerTypeId { get; set; }
        public SelectList DryerTypeList { get; set; }

    }

}