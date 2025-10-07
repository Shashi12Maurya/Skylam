using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{

    public class OrderSearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string Session_Year { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }
        public string Code { get; set; }

        public int ChkOrderDateFromInt { get; set; }
        public DateTime OrderdateFrom { set; get; }

        public int ChkOrderDateToInt { get; set; }
        public DateTime OrderDateTo { set; get; }

        public int ChkDeliveryDateFromInt { get; set; }
        public DateTime DeliveryDateFrom { set; get; }

        public int ChkDeliveryDateToInt { get; set; }
        public DateTime DeliveryDateTo { set; get; }

        public int ChkCancelStatusInt { get; set; }
        public int IsReportForPRD { get; set; }
        public int IsShoesOrder { get; set; }

        public int CloseStatus { get; set; }

        public int ReportType { get; set; }
        public long OrderId { get; set; }
        public int BrandId { get; set; }
        public long FitemId { get; set; }
        public long OrderMasterID { set; get; }
        public int? ThicknessId { set; get; }
        public string MasterCode { set; get; }
        public string MasterFinish { set; get; }
        public long? FItemCategory_ID { get; set; }
        public long? FItemSubCategory_ID { get; set; }
        public int? FinishId { get; set; }
        public long MasterFinishId { get; set; }
        public long FactoryId { get; set; }
        //public int ThicknessId { get; set; }
        //public string MasterCode { get; set; }
        public int? Color { set; get; }
        #region Order Priority
        public long OrderProductionPriorityId { get; set; }
        //public long OrderMasterID { get; set; }
        public DateTime OrderProductionPriorityDatee { set; get; }
        public int ChkOrderProductionPriorityDateFromInt { get; set; }
        public DateTime OrderProductionPriorityDateFrom { set; get; }
        public int ChkOrderProductionPriorityDateToInt { get; set; }
        public DateTime OrderProductionPriorityDateTo { set; get; }
        public long? ProductId { get; set; }
        public int UserId { get; set; }
        #endregion
        public int SalesPersonId { get; set; }
        public DateTime OrderApprovedDateFrom { get; set; }
        public int ChkOrderApprovedDateFromInt { get; set; }
        public DateTime OrderApprovedDateTo { get; set; }
        public int ChkOrderApprovedDateToInt { get; set; }
        public int OrderApprovedStatusId { get; set; }
    }
    public class JsonForOrder
    {
        public List<ViewSaleOrderDetails> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForBalWP
    {
        public List<ViewBalanceOrderForWP> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForBalDispatch
    {
        public List<ViewBalanceOrderForDispatchReport> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForCloseList
    {
        public List<ViewSaleOrderSheetClose> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForMasterOrder
    {
        public List<ViewSaleOrder> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForBalOrderForProduction
    {
        public List<ViewOrderStockReservation> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForOrderProductionPriority
    {
        public List<ViewOrderProductionPriority> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForOrderVsStocks
    {
        //public List<ViewBalanceSaleOrderForScanning> data { get; set; }
        public List<ViewBalanceOrderWithStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForOrderBalForDispatch
    {
        public List<ViewBalanceOrderWithScanQty> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForBalanceOrderForProduction
    {
        public List<ViewBalanceOrderForProduction> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
