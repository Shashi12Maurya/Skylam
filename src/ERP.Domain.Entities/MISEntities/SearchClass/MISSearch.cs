using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class MISSearch : DataTablesSearchOptions
    {
        public long? ProductId { get; set; }
        public string GradeCode { get; set; }
        public int? BrandId { get; set; }
        public int? FinishId { get; set; }
        public long? CategoryId { get; set; }
        public long? SubCategoryId { get; set; }
        public long? ProductStatusId { get; set; }
        public int? ThicknessId { get; set; }
        public int Stock { get; set; }
        public string MasterCode { get; set; }
        public string MasterFinish { get; set; }
        public int ChkAsOnDateInt { set; get; }
        public DateTime AsOnDate { set; get; }
        public string MultiCategoryIds { get; set; } // e.g., "108,109"
        public string UnitNames { get; set; } // e.g., "SPLHapur,SKYLAM,SKYDECOR"
        public int ChkCreateDateFromInt { get; set; }
        public DateTime? CreateDateFrom { set; get; }
        public int ChkCreateDateToInt { get; set; }
        public DateTime? CreateDateTo { set; get; }
        public long FItemId { get; set; }
        public long FactoryId { get; set; }
        public int SalesPersonId { get; set; }
        public long? BuyerId { get; set; }
        public int ChkOrderDateFromInt { get; set; }
        public DateTime OrderdateFrom { set; get; }
        public int ChkOrderDateToInt { get; set; }
        public DateTime OrderDateTo { set; get; }
        public string Code { set; get; }
        public string BatchNo { set; get; }
        public int NoofDays { set; get; }
        public int ChkDispatchCompleteDateFromInt { get; set; }
        public int ChkDispatchCompleteDateToInt { get; set; }
        public DateTime DispatchCompleteDateFrom { set; get; }
        public DateTime DispatchCompleteDateTo { set; get; }
        public long? OrderMasterId { set; get; }
        public long? EmployeeId { set; get; }
        public int DispatchStatusId { get; set; }
    }
    public class JsonForProductStockOfAllUnit
    {
        public List<ViewProductStockOfAllUnit> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForRMWiseSales
    {
        public List<ViewOrderSalesMenList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForAgingList
    {
        public List<ViewAgingList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForMISDispatchList
    {
        public List<ViewMISDispatchList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForSalesOrderPendingReport
    {
        public List<ViewSalesOrderPendingReport> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
