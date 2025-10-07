using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.BatchRecipe.Models
{
    public class BatchRecipeModel
    {
        [Display(Name = "Raw Material")]
        public long RItem_ID { set; get; }
        public long CompositionChildId { set; get; }

        public long CompositionMasterId { set; get; }
        public int Qty { set; get; }

        public SelectList RawMaterialList { get; set; }
        public SelectList BatchNoList { get; set; }
        public long BatchSNo { get; set; }
        [Display(Name = "Batch Date")]
        public DateTime BatchDate { get; set; }
        [Display(Name = "Batch Lot No.")]
        public long BatchLotNo { get; set; }
        public DateTime BatchLotDate { get; set; }
        [Display(Name = "Shift")]
        public int ShiftId { get; set; }
        public SelectList ShiftList { get; set; }
        [Display(Name = "Kettle No.")]
        public int KettleNo { get; set; }
        [Display(Name = "Type Of Batch")]
        public int CompositionTypeId { get; set; }
        public SelectList CompositionTypeList { get; set; }
        [Display(Name = "Supervisor")]
        public int SupervisorId { get; set; }
        public SelectList SupervisorList { get; set; }
        [Display(Name = "Helper")]
        public int HelperId { get; set; }
        public SelectList HelperList { get; set; }
        [Display(Name = "Nett")]
        public double NetQty { get; set; }
        [Display(Name = "Net Loss")]
        public double NetLoss { get; set; }
        [Display(Name = "Yield %")]
        public double YieldPer { get; set; }
        [Display(Name = "Transfer To Tank")]
        public double TransferToTank { get; set; }
        [Display(Name = "W.Distilled")]
        public double WDistilled { get; set; }
        [Display(Name = "Final Qty")]
        public double FinalQty { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int EditMode { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        [Display(Name = "No. Of Batch")]
        public int NoOfBatch { set; get; }

        public List<BatchRecipeChildModel> BatchRecipeChildModel { get; set; }
        [Display(Name = "Press/Machine")]
        public long PressId { get; set; }
        public SelectList PressList { get; set; }
        public List<CH_ViewBatchComposition> CH_ViewBatchComposition { get; set; }
    }
}