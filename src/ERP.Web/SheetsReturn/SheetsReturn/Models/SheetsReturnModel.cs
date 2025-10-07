using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SheetsReturn.Models
{
    public class SheetsReturnModel
    {
        [Display(Name = "Ref No.")]
        public long SheetsReturnId { get; set; }
        public long DispatchId { get; set; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Order")]
        public long OrderId { get; set; }
        public SelectList GetSaleOrderList { set; get; }
        public SelectList BuyerList { get; set; }
        public string OrderNo { get; set; }
        public string SheetsReturnNo { get; set; }
        public long SheetsReturnSNo { get; set; }
        public DateTime SheetsReturnDate { get; set; }
        public string VehicleNo { get; set; }
        public string Driver { get; set; }
        public string ContactNo { get; set; }
        public int Quantity { get; set; }
        public int TotalQty { get; set; }
        public int SheetsReturnStatus { get; set; }
        public string QRCode { get; set; }
        [Display(Name = "DispatchComplete")]
        public bool ChkIsCompleteDispatch { get; set; }
        public int IntIsCompleteDispatch { get; set; }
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
        [Display(Name = "Sheets Return Status")]
        public int SheetsReturnStatusId { set; get; }
        public SelectList SheetsReturnStatusList { set; get; }
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        public SelectList ThicknessList { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { set; get; }
        public SelectList MasterFinishList { get; set; }
        public SelectList DispatchNoList { get; set; }
        //public string OrderIds { get; set; }
        public string RefNo { get; set; }
        public string Remarks { get; set; }
        public SelectList RefNoList { get; set; }
    }
    public class DispatchChildModel
    {
        public long SheetsReturnChildId { get; set; }
        public long SheetsReturnId { get; set; }
        public string QRCode { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public long ProductId { get; set; }
        public long OrderMasterId { get; set; }
        public int ScanUserId { get; set; }
        public int Quantity { get; set; }
    }
}