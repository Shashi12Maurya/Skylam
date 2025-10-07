using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ERP.Domain.Entities
{
    public class ProductOpStockSearch : DataTablesSearchOptions
    {
        public long? ProductId { get; set; }
        public string ScanQR { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long RackID { set; get; }
        public int UserID { set; get; }
        public string BatchNo { get; set; }
        public string LoadId { get; set; }
        public string GradeCode { get; set; }
        public int? BrandId { get; set; }
        public int? FinishId { get; set; }
        public string QRCode { get; set; }
        public long ProductOpStockId { get; set; }
        public long? CategoryId { get; set; }
        public long? SubCategoryId { get; set; }
        public long? ProductStatusId { get; set; }
        public int? ThicknessId { get; set; }
        public int Stock { get; set; }
        public long? ItemCodeId { set; get; }
        public long MasterFinishId { set; get; }
        public string MasterCode { get; set; }
        public string MasterFinish { get; set; }
        public long GradeChangeLogId { get; set; }
        public long ProductOpStockLogId { get; set; }
        public long? FitemId { get; set; }
        public string ReasonForDelete { get; set; }
        public string Name { get; set; }
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int ChkQRCodeDeleteDateTimeFromInt { get; set; }
        public DateTime QRCodeDeleteDateTimeFrom { set; get; }

        public int ChkQRCodeDeleteDateTimeToInt { get; set; }
        public DateTime QRCodeDeleteDateTimeTo { set; get; }
        public string OldGradeCode { get; set; }
        public string NewGradeCode { get; set; }
        public DateTime GradeUpdateTime { get; set; }
        public int ChkGradeUpdateTimeFromInt { get; set; }
        public DateTime GradeUpdateTimeFrom { set; get; }

        public int ChkGradeUpdateTimeToInt { get; set; }
        public DateTime GradeUpdateTimeTo { set; get; }
        public DateTime MoveAwayTime { get; set; }
        public int ChkMoveAwayTimeFromInt { get; set; }
        public DateTime MoveAwayTimeFrom { set; get; }

        public int ChkMoveAwayTimeToInt { get; set; }
        public DateTime MoveAwayTimeTo { set; get; }
        public long ProductMoveAwayLogId { get; set; }
        public long PressId { get; set; }
        public string Press { get; set; }
        public long LoadNo { get; set; }
        public long QCId { get; set; }
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string Code { get; set; }
        public long PRDId { get; set; }
        public int ChkAsOnDateInt { set; get; }
        public DateTime AsOnDate { set; get; }
        public string[] MultipleQRCode { get; set; }
        //public List<string> lstQRCode { set; get; }
    }

    public class JsonForProductOpStockList
    {
        public List<ViewProductOPStockSummary> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForProductStockList
    {
        public List<ViewProductStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductMinLevelReport
    {
        public List<ViewProductMinLevelReport> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForDeleteProductStockList
    {
        public List<ViewProductOpStockLog> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductGradeChange
    {
        public List<ViewGradeChangeLog> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForProductRackChange
    {
        public List<ViewProductRackChangeLog> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductionQCVerified
    {
        public List<ViewProductionQCVerifyMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductionReport
    {
        public List<ViewProductionQCVerifyDetails> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductionQCItemWise
    {
        public List<QC_ViewItemWise> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForBalanaceQRForQC
    {
        public List<ViewBalanaceQRForQC> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
