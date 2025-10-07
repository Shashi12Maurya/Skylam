using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProcessSearch : DataTablesSearchOptions
    {
        public long PlanId { get; set; }
        public long PlanChildId { get; set; }
        public long ContractorId { get; set; }
        public string Code { get; set; }
        public long BuyerId { get; set; }
        public string PartyCode { get; set; }
        public int ProcessID { get; set; }
        public string PlanNo { get; set; }
        public string OrderNo { get; set; }
        public string ProcessNo { get; set; }
        public DateTime ProcessDate { get; set; }
        public bool ChkProcessDate { get; set; }
        public int ChkProcessDateInt { get; set; }
        public string Comp_Name { get; set; }
        public long PRMasterId { get; set; }
        public int IsRead { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public int IsProcessReceive { get; set; }
        public int IsFloorReport { get; set; }
        public int WorkPlanStatusId { get; set; }
        public int OrderBy { get; set; }
        public int ReportType { get; set; }
        public int MonthId { get; set; }
        public int YearName { get; set; }
        public int DeliveryDays { get; set; }
        public string SizePartyCode { get; set; }
        public long RItemID { get; set; }
        public int UserId { get; set; }
        public int StockFilterId { get; set; }
        public long ToBranchId { get; set; }
        public long FromBranchId { get; set; }
        public string PGPNo { get; set; }
        public int ReturnStatusId { get; set; }
        public int MakePGP { get; set; }
        public long[] PlanIdForViewOrderStatus { get; set; }
    }

    public class JsonForProcessList
    {
        public List<ViewProcessExecutionList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProcessRecv
    {
        public List<ViewProcessRecvList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForFloor
    {
        public List<ViewProcessExecutionMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProcessRecvMaster
    {
        public List<ViewProcessRecvMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPGPList
    {
        public List<ViewPGPList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }

    }
    public class JsonForPGPRecvList
    {
        public List<ViewPGPRecvList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
