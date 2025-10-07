using ERP.Domain.Entities;
using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class DryerSearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
        public string Code { get; set; }
        public long OrderId { get; set; }
        public int BrandId { get; set; }
        public long ProductId { get; set; }
        public long OrderMasterID { set; get; }
        public string MasterCode { set; get; }
        public int UserId { get; set; }
        public DateTime DryerPlanDate { get; set; }
        public int ChkDryerPlanDateFromInt { get; set; }
        public DateTime DryerPlanDateFrom { set; get; }
        public int ChkDryerPlanDateToInt { get; set; }
        public DateTime DryerPlanDateTo { set; get; }
        public string DryerPlanNo { get; set; }
        public int DryerTypeId { get; set; }
        //
        public string KraftPaperCuttingPlanNo { get; set; }
        public string CuttingEntryNo { get; set; }

        public DateTime KraftPaperCuttingPlanDate { get; set; }
        public int ChkKraftPaperCuttingPlanDateFromInt { get; set; }
        public DateTime KraftPaperCuttingPlanDateFrom { set; get; }
        public int ChkKraftPaperCuttingPlanDateToInt { get; set; }
        public DateTime KraftPaperCuttingPlanDateTo { set; get; }
        public long KraftPaperCuttingPlanMasterId { set; get; }
        public DateTime DailyCuttingPlanDate { get; set; }
        public int ChkDailyCuttingEntryDateFromInt { get; set; }
        public DateTime DailyCuttingEntryDateFrom { set; get; }
        public int ChkDailyCuttingEntryDateToInt { get; set; }
        public DateTime DailyCuttingEntryDateTo { set; get; }
        public int ShiftId { get; set; }

        public long KraftPaperId { get; set; }
        public string RoleBatchNo { get; set; }
    }
}
public class JsonForOrderForDryer
{
    public List<ViewOrderForDryerPlan> data { get; set; }
    public long recordsFiltered { get; set; }
    public long recordsTotal { get; set; }
}
public class JsonForDryerPlanMasterList
{
    public List<ViewDryerPlanMasterList> data { get; set; }
    public long recordsFiltered { get; set; }
    public long recordsTotal { get; set; }
}
public class JsonForKPPlanMasterList
{
    public List<ViewKraftPaperCuttingPlanMaster> data { get; set; }
    public long recordsFiltered { get; set; }
    public long recordsTotal { get; set; }
}
public class JsonForDailyCuttingPlanMasterList
{
    public List<ViewDailyCuttingPlanMasterList> data { get; set; }
    public long recordsFiltered { get; set; }
    public long recordsTotal { get; set; }
}
public class JsonForDailyCuttingDetailsList
{
    public List<ViewDailyCuttingPlanList> data { get; set; }
    public long recordsFiltered { get; set; }
    public long recordsTotal { get; set; }
}