using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class InvoiceSearch : DataTablesSearchOptions
    {
        public long BuyerID { get; set; }
        public string OrderNo { get; set; }
        public string InvoiceNo { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }
        public string FinalDestination { get; set; }
        public int CID { get; set; }
        public string Session_Year { get; set; }
        public long SupplierId { get; set; }
        public long RItem_ID { get; set; }
        public string DeliveryStatus { get; set; }
        public short? CancelStatus { get; set; }
        public short? POBalaceTypeId { get; set; } //
        public string PONO { get; set; }
        public int ChkPODateFromInt { get; set; }
        public DateTime PODateFrom { set; get; }

        public int ChkPODateToInt { get; set; }
        public DateTime PODateTo { set; get; }

        public int ChkDeliveryDateFromInt { get; set; }
        public DateTime DeliveryDateFrom { set; get; }

        public int ChkDeliveryDateToInt { get; set; }
        public DateTime DeliveryDateTo { set; get; }
        public string RMName { get; set; }
        public long RMCategoryID { get; set; }
        public long RMSubCategoryID { get; set; }

        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

        public long BranchID { get; set; }
        public int ChkCreationDateFromInt { get; set; }
        public DateTime CreationDateFrom { set; get; }

        public int ChkCreationDateToInt { get; set; }
        public DateTime CreationDateTo { set; get; }
    }
    public class DataTableJsonModelForDomesticInvoice
    {
        public List<INV_ViewDomesticInvoiceList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
     public class JsonForInvoiceDispatchList
    {
        public List<INV_ViewDispatchMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
