using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductionPlan.Models
{
    public class ProductionPlanModel
    {
        public long ProductionPlanId { get; set; }
        public long ProductionPlanChildId { get; set; }
        [Display(Name = "Press")]
        public long PressId { get; set; }
        [Display(Name = "Side")]
        public int ProductionSideId { get; set; }
        public SelectList ProductionSideList { get; set; }
        [Display(Name = "Load")]
        public long LoadNo { get; set; }
        public string Remarks { get; set; }
        [Display(Name = "Plan Date")]
        public DateTime PlanDate { get; set; }
        [Display(Name = "PRD Id")]
        public long PRDId { get; set; }
        public SelectList PRDIdList { get; set; }
        public int PlanBy { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public SelectList PressList { get; set; }
        [Display(Name = "Day lite")]
        public long DayLiteId { get; set; }
        public int DayLite { get; set; }
        public SelectList DayLiteList { get; set; }      

        [Display(Name = "Master Finish")]
        public long MasterFinishId { get; set; }
        public SelectList MasterFinishList { get; set; }
        [Display(Name = "Thickness")]
        public long ThicknessId { get; set; }
        public SelectList ThicknessList { get; set; }
        [Display(Name = "Plan Qty")]
        public int PlanQty { get; set; }
        [Display(Name = "Total Qty")]
        public int TotalPlanQty { get; set; }
        [Display(Name = "Order No.")]
        public string OrderNo { get; set; }
        public string ProductCode { get; set; }
        public int OrderQty { get; set; }
        public int BalanceForScanning { get; set; }
        public string MasterFinish { get; set; }
        public string FinishName { get; set; }
        public string THName { get; set; }
        public List<ProductionPlanChildModel> ProductionPlanChildModel { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public double BalanceForProductionPlan { get; set; }
        public int EditMode { get; set; }
        public int PlannedQty { get; set; }
        [Display(Name = "Order")]
        public long OrderId { get; set; }
        public SelectList OrderNoList { get; set; }
        [Display(Name = "Product")]
        public long ProductId { get; set; }
        public SelectList ProductList { get; set; }
        [Display(Name = "Shift")]
        public long ShiftId { get; set; }
        public SelectList ShiftList { get; set; }
        [Display(Name = "Tissue/Barrier")]
        public int TissueOrBarrierId { get; set; }
        public String TissueOrBarrierName { get; set; }
        public SelectList TissueOrBarrierList { get; set; }
        [Display(Name = "Range")]
        public int RangeId { get; set; }
        public string RangeName { get; set; }
        public SelectList RangeList { get; set; }
        public int RCId { get; set; }
        public string RCName { get; set; }
        public SelectList RCList { get; set; }
        public string QCGrade { get; set; }
        [Display(Name = "Error Code")]
        public int ErrorCodeId { get; set; }
        public SelectList ErrorCodeList { get; set; }
        public int NoOfPlate { get; set; }
        [Display(Name = "Finish")]
        public long FinishId { get; set; }
        public SelectList FinishList { get; set; }
        [Display(Name = "Running Day Lite")]
        public int RunningDayLiteId { get; set; }
        public SelectList RunningDayLiteList { get; set; }
        public List<ViewBalanceOrderForProduction> ViewBalanceOrderForProduction { get; set; }
        public string EditModeConfirmation { get; set; }
        public long SNo { get; set; }
        [Display(Name = "Report Type")]
        public int ReportTypeId { get; set; }
        public SelectList ReportTypeList { get; set; }
        [Display(Name = "Master Code")]
        public string MasterCode { set; get; }
        public SelectList ItemCodeList { get; set; }
        public SelectList ProductCodeList { get; set; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList PartyList { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { set; get; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public SelectList BuyerList { get; set; }
        public List<ViewProductionPlanDetails> ViewProductionPlanDetails { get; set; }

    }

    public partial class ProductionPlanChildModel
    {
        public long ProductionPlanChildId { get; set; }
        public long ProductionPlanId { get; set; }
        
        public long MasterFinishId { get; set; }
       // public long ThicknessId { get; set; }
        public int PlanQty { get; set; }
        public long OrderId { get; set; }
        [Display(Name = "Day lite")]
        public long DayLiteId { get; set; }
        public SelectList DayLiteList { get; set; }
        public string OrderNo { get; set; }
        public string ProductCode { get; set; }
        public string MasterFinish { get; set; }
        public string ThicknessName { get; set; }
        public int DayLite { get; set; }
        public long SNo { get; set; }
        public long ProductId { get; set; }

        [Display(Name = "Tissue/Barrier")]
        public int TissueOrBarrierId { get; set; }
        public SelectList TissueOrBarrierList { get; set; }
        [Display(Name = "Range")]
        public int RangeId { get; set; }
        public SelectList RangeList { get; set; }
        public int RCId { get; set; }
        public SelectList RCList { get; set; }
        public string QCGrade { get; set; }
        [Display(Name = "Error Code")]
        public long ErrorCodeId { get; set; }
        public SelectList ErrorCodeList { get; set; }
        public string TissueOrBarrierName { get; set; }
        public string RangeName { get; set; }
        public string RCName { get; set; }
        public string ErrorCode { get; set; }
        public int NoOfPlate { get; set; }
        [Display(Name = "Finish")]
        public long FinishId { get; set; }
        public SelectList FinishList { get; set; }
        public string FinishName { get; set; }
        [Display(Name = "Thickness")]
        public int ThicknessId { get; set; }
        public SelectList ThicknessList { get; set; }
        public int RunningDayLiteId { get; set; }
        public SelectList RunningDayLiteList { get; set; }
    }
}