using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class POSearch : DataTablesSearchOptions
    {
        public long BuyerID { get; set; }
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

        public string BillOfEntryNo { get; set; }
        public string CName { get; set; }
        public double Conversion { get; set; }
        public int ChkInvoiceDateFromInt { get; set; }
        public DateTime InvoiceDateFrom { set; get; }
        public int ChkInvoiceDateToInt { get; set; }
        public DateTime InvoiceDateTo { set; get; }
        public int ChkBillOfEntryDateFromInt { get; set; }
        public DateTime BillOfEntryDateFrom { set; get; }
        public int ChkBillOfEntryDateToInt { get; set; }
        public DateTime BillOfEntryDateTo { set; get; }
        public int POTypeId { get; set; }
        public short? ApprovedStatus { get; set; }
        public int UpComingPOIn { set; get; }
        public long ShipToId { get; set; }
        public int POTransitTagId { get; set; }
        public long POID { get; set; }
    }

    public class JsonForPOList
    {
        public List<ViewPOPrint> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPOApproval
    {
        public List<ViewPOApprovalList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPOBal
    {
        public List<ViewPOBalance> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForRunningPO
    {
        public List<ViewRunningPOList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForDelayedMaterial
    {
        public List<ViewDelayedMaterial> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForImportFormList
    {
        public List<ViewImportForm> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class PODetailsWithPORMSechdulingList
    {
        public List<ViewPOPrint> ViewPOPrint { get; set; }
        public List<ViewPORMSechduling> ViewPORMSechduling { get; set; }
    }

    public class JsonForPOMasterList
    {
        public List<ViewPOMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
