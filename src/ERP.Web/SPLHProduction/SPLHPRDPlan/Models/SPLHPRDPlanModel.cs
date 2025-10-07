using ERP.Web.Areas.ReceiveOrder.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SPLHPRDPlan.Models
{
    public class SPLHPRDPlanModel
    {
        public long PRDPlanChildID { get; set; }
        public long PRDPlanMasterID { get; set; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        [Display(Name = "Press/Machine")]
        public long PressMasterId { set; get; }
        [Display(Name = "Plan NO")]
        public string PlanNo { set; get; }
        public string RM { set; get; }
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        [Display(Name = "No Of Role")]
        public int NoofRole { set; get; }
        [Display(Name = "No Of QR")]
        public int NoofQR { set; get; }

        [Display(Name = "Plan Date")]
        public DateTime PlanDate { set; get; }
        public DateTime EntryDate { set; get; }
        public SelectList ProductList { get; set; }
        public SelectList PressList { get; set; }
        public int EditMode { set; get; }
        public int SNo { get; set; }


        public bool ChkPlandatefrom { get; set; }
        public int ChkPlanDateFromInt { get; set; }
        public bool ChkPlandateto { get; set; }
        public int ChkPlanDateToInt { get; set; }
        [Display(Name = "Plan Date From")]
        public DateTime PlandateFrom { set; get; }
        [Display(Name = "Plan Date To")]
        public DateTime PlanDateTo { set; get; }

        public string Name { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public string RawMaterialCode { get; set; }
        public List<SPLHPRDPlanChildModel> SPLHPRDPlanChildModel { get; set; }
        public string Remark { get; set; }
        [Display(Name = "Plan Name")]
        public string PlanName { get; set; }
    }
    public class SPLHPRDPlanChildModel
    {
        public long PRDPlanChildID { get; set; }
        public long PRDPlanMasterID { get; set; }
        [Display(Name = "Product")]
        public long FItemId { set; get; }
        public int NoofRole { set; get; }
        public int NoofQR { set; get; }
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public string Name { get; set; }
        public string RawMaterialCode { get; set; }

    }
}