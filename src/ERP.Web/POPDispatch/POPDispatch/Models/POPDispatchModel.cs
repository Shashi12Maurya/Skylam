using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.POPDispatch.Models
{
    public class POPDispatchModel
    {
        [Display(Name = "POP Dispatch No.")]
        public long POPDispatchMasterId { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        public SelectList BuyerList { get; set; }
        public string POPDispatchNo { get; set; }
        public long POPDispatchSNo { get; set; }
        public DateTime POPDispatchDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int Quantity { get; set; }
        public int TotalQty { get; set; }
        public int POPDispatchCompleteStatus { get; set; }
        public string QRCode { get; set; }
        [Display(Name = "DispatchComplete")]
        public bool ChkIsCompletePOPDispatch { get; set; }
        public int IntIsCompletePOPDispatch { get; set; }
        public int NoOfScannedQR { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public bool ChkRemoveSSheets { get; set; }
        //public int IsRMRequired { get; set; }
        [Display(Name = "Date To")]
        public bool RdoQROrProduct { get; set; }
        [Display(Name = "Product")]
        public long ProductId { get; set; }
        public SelectList ProductList { get; set; }
        [Display(Name = "Grade")]
        public long GradeId { get; set; }
        public SelectList GradeList { get; set; }
        public string GradeCode { get; set; }
        [Display(Name = "Brand")]
        public long BrandId { get; set; }
        public SelectList BrandList { get; set; }
        [Display(Name = "Finish")]
        public long FinishId { get; set; }
        public SelectList FinishList { get; set; }
        [Display(Name = "Category")]
        public long CategoryId { get; set; }
        public SelectList CategoryList { get; set; }
        [Display(Name = "Sub Category")]
        public long SubCategoryId { get; set; }
        public SelectList SubCategoryList { get; set; }
        [Display(Name = "Reason For Delete")]
        public string ReasonForDelete { get; set; }
        [Display(Name = "Dispatch Status")]
        public int POPDispatchStatusId { set; get; }
        public SelectList POPDispatchStatusList { set; get; }
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        public SelectList ThicknessList { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { set; get; }
        public SelectList MasterFinishList { get; set; }
        public SelectList POPDispatchNoList { get; set; }
        public bool ChkPOPDispatchCompleteDateFrom { get; set; }
        public int ChkCompleteDateFromInt { get; set; }
        public bool ChkPOPDispatchCompleteDateTo { get; set; }
        public int ChkCompleteDateIntTo { get; set; }
        [Display(Name = "Complete Date From")]
        public DateTime POPDispatchCompleteDateFrom { set; get; }
        [Display(Name = "Complete Date To")]
        public DateTime POPDispatchCompleteDateTo { set; get; }
    }
    public class POPDispatchChildModel
    {
        public long POPDispatchMasterId { get; set; }
        public long POPDispatchChildId { get; set; }
        public string QRCode { get; set; }
    }
}