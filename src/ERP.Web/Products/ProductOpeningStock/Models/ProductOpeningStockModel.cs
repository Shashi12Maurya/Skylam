using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.ProductOpeningStock.Models
{
    public class ProductOpeningStockModel
    {
        public long ProductOpStockId { get; set; }
        [Display(Name = "Product")]
        public long ProductId { set; get; }
        public SelectList ProductList { set; get; }
        [Display(Name = "Store")]
        public long StoreId { set; get; }
        public string StoreName { set; get; }
        public SelectList StoreNameList { set; get; }
        [Display(Name = "Rack Number")]
        public long RackID { get; set; }
        [Display(Name = "QR Code")]
        public string QRCode { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateIntTo { get; set; }
        [Display(Name = "Date From")]
        public DateTime DateFrom { set; get; }
        [Display(Name = "Date To")]
        public DateTime DateTo { set; get; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        [Display(Name = "Rack QR")]
        public string RackQRCode { get; set; }
        [Display(Name = "Product QR")]
        public string ProductQRCode { get; set; }
        public long ProductQRCodeId { get; set; }

        [Display(Name = "User")]
        public int UserID { get; set; }
        public SelectList UserList { get; set; }
        [Display(Name = "Rack No.")]
        public string RackNo { get; set; }

        [Display(Name = "Raw Material")]
        public long RitemID { get; set; }

        [Display(Name = "Supplier")]
        public long SupplierID { get; set; }

        [Display(Name = "Opening Stock")]
        public double OpeningStockQty { get; set; }
        public string OpeningStockQtyUnit { get; set; }

        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        //public int UserID { get; set; }

        //[Display(Name = "RM Category")]
        //public long CategoryID { get; set; }
        //public string CategoryName { get; set; }
        //public SelectList RMCategoryList { set; get; }

        //[Display(Name = "RM Sub Category")]
        //public long SubCategoryID { get; set; }
        //public string SubCategoryName { get; set; }
        //public SelectList RMSubCategoryList { set; get; }
        public string RMName { get; set; }
        public SelectList RMList { set; get; }
        public string SupplierName { get; set; }
        public SelectList SupplierList { set; get; }

        //public string RackNo { get; set; }
        public SelectList RackNoList { set; get; }

        [Display(Name = "Unit")]
        public string Unit { get; set; }

        [Display(Name = "Qty(Side/Roll)")]
        public double Side { get; set; }

        [Display(Name = "Batch/LotNo")]
        public string LotNo { get; set; }
        public int IsBatchOfRM { set; get; }
        public double Rate { set; get; }
        public double Amount { set; get; }
        [Display(Name = "Conversion Factor")]
        public double ConversionFactor { set; get; }
        [Display(Name = "Supplier Rate")]
        public double SupplierRate { set; get; }
        [Display(Name = "PUnit")]
        public string PUnit { get; set; }
        [Display(Name = "Opening Date")]
        public DateTime OpeningStockEntryDate { get; set; }
        [Display(Name = "Grade")]
        public string GradeCode { get; set; }
        public SelectList GradeList { set; get; }
        [Display(Name = "Batch No")]
        public string BatchNo { get; set; }
        [Display(Name = "Vch No(From QC)")]
        public string LoadId { get; set; }
        public SelectList GradeCodeList { get; set; }
        public List<ViewProductOpStockDetails> ViewProductOpStockDetails { get; set; }
        public List<ProductOpeningStockModelForRackMove> ProductOpeningStockModelForRackMove { get; set; }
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
        [Display(Name = "Product Status")]
        public long ProductStatusId { get; set; }
        public SelectList ProductStatusList { get; set; }
        [Display(Name = "Thickness")]
        public int ThicknessId { set; get; }
        public SelectList ThicknessList { set; get; }
        [Display(Name = "Stock")]
        public int Stock { get; set; }
        public SelectList StockList { set; get; }
        [Display(Name = "Master Code")]
        public long ItemCodeId { set; get; }
        public SelectList ItemCodeList { get; set; }
        [Display(Name = "Master Finish")]
        public long MasterFinishId { set; get; }
        public SelectList MasterFinishList { get; set; }

        //archi
        public bool ChkQRCodeDeleteDateTimeFrom { get; set; }
        public int ChkQRCodeDeleteDateTimeFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime QRCodeDeleteDateTimeFrom { set; get; }
        //Search Date To
        public bool ChkQRCodeDeleteDateTimeTo { get; set; }
        public int ChkQRCodeDeleteDateTimeToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime QRCodeDeleteDateTimeTo { set; get; }
        [Display(Name = "Reason For Delete")]
        public string ReasonForDelete { get; set; }
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Display(Name = "Product")]
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool ChkGradeUpdateTimeFrom { get; set; }
        public int ChkGradeUpdateTimeFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime GradeUpdateTimeFrom { set; get; }
        //Search Date To
        public bool ChkGradeUpdateTimeTo { get; set; }
        public int ChkGradeUpdateTimeToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime GradeUpdateTimeTo { set; get; }
        [Display(Name = "Old Grade Code")]
        public string OldGradeCode { get; set; }
        [Display(Name = "New Grade Code")]
        public string NewGradeCode { set; get; }
        public bool ChkMoveAwayTimeFrom { get; set; }
        public int ChkMoveAwayTimeFromInt { get; set; }
        [Display(Name = "Date From")]
        public DateTime MoveAwayTimeFrom { set; get; }
        //Search Date To
        public bool ChkMoveAwayTimeTo { get; set; }
        public int ChkMoveAwayTimeToInt { get; set; }
        [Display(Name = "Date To")]
        public DateTime MoveAwayTimeTo { set; get; }
        public long OldRackId { get; set; }
        [Display(Name = "Old Rack No")]
        public string OldRackNo { get; set; }
        public long NewRackId { get; set; }
        [Display(Name = "New Rack No")]
        public string NewRackNo { set; get; }
        public long ProductMoveAwayLogId { get; set; }
        [Display(Name = "Date")]
        public DateTime MoveAwayTime { set; get; }
        [Display(Name = "Error Code")]
        public long ErrorCodeId { get; set; }
        public SelectList ErrorCodeList { get; set; }
        [Display(Name = "Source Of QR")]
        public int SourceOfQRId { get; set; }
        public SelectList SourceOfQRList { set; get; }
        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }
        [Display(Name = "Ref No.")]
        public long SheetsReturnId { get; set; }
        public SelectList BuyerList { get; set; }
        public SelectList RefNoList { get; set; }
        public long QCVerifyId { get; set; }
        [Display(Name = "QCScanning Compllete")]
        public bool ChkIsCompleteQCScanning { get; set; }
        public int IntIsCompleteQCScanning { get; set; }
        public string Remarks { get; set; }
        public SelectList PressList { get; set; }
        [Display(Name = "Report Type")]
        public int ReportTypeId { get; set; }
        public SelectList ReportTypeList { get; set; }
        [Display(Name = "Press")]
        public long PressId { get; set; }
        [Display(Name = "Load No.")]
        public long LoadNo { get; set; }
        [Display(Name = "PRD Id")]
        public long PRDId { get; set; }
        public bool ChkRemoveSheets { get; set; }
        [Display(Name = "QC ID")]
        public long QCId { get; set; }
                                        
        public SelectList ProductCodeList { get; set; }
        public SelectList PartyList { get; set; }
        public SelectList QCIdList { get; set; }
        [Display(Name = "Order No")]
        public string OrderNo { get; set; }
        public int ChkAsOnDateInt { set; get; }
        public bool ChkAsOnDate { set; get; }
        [Display(Name = "As on Date")]
        public DateTime AsOnDate { set; get; }
        public List<ProductionQCVerifyMaster> lstProductionQCVerifyMaster { set; get; }
        [Display(Name = "Master Code")]
        public string MasterCode { get; set; }

    }

    public class ProductOpeningStockModelForRackMove
    {
        public long ProductOpStockId { get; set; }
        public long RackID { get; set; }
    }
}