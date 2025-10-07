using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class WorkPlanSearch : DataTablesSearchOptions
    {
        public long ProductCategoryID { set; get; }
        public long ProductSubCategoryID { set; get; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string OrderNo { get; set; }
        public string PlanNo { get; set; }
        public long ContractorId { set; get; }
        public long ProcessId { set; get; }
        public string Session_Year { get; set; }
        public int MonthId { get; set; }
        public string Monthname { get; set; }
        public int YearId { get; set; }
        public int YearName { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long BuyerId { get; set; }
        public long PlanId { get; set; }
        public int WorkPlanStatusId { get; set; }
        public int MaxNoOfItem { get; set; }
        public long BranchId { get; set; }
    }
    public class JsonForWP
    {
        public List<ViewWorkPlan> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForContractorPayment
    {
        public List<ViewContractorPayment> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
