using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace ERP.Domain.Entities
{
    public class ScrapProcessSearch : DataTablesSearchOptions
    {
        public long ShiftId { get; set; }
        public long RItem_ID { get; set; }
        public string ScrapProcessNo { get; set; }
        public int ChkProcessDateFromInt { get; set; }
        public int ChkProcessDateToInt { get; set; }
        public DateTime ProcessdateFrom { set; get; }
        public DateTime ProcessDateTo { set; get; }

        //Plan
        public long PressMasterId { get; set; }
        public string PlanNo { get; set; }
        public long FItemId { set; get; }
        public bool ChkPlandatefrom { get; set; }
        public int ChkPlanDateFromInt { get; set; }
        public bool ChkPlandateto { get; set; }
        public int ChkPlanDateToInt { get; set; }
        public DateTime PlandateFrom { set; get; }
        public DateTime PlanDateTo { set; get; }

        //PRD Scrap
        public DateTime ProductionScrapDate { get; set; }
        public bool ChkDateFrom { get; set; }
        public int ChkDateFromInt { get; set; }
        public bool ChkDateTo { get; set; }
        public int ChkDateToInt { get; set; }
        public DateTime DateFrom { set; get; }
        public DateTime DateTo { set; get; }
    }

  
    public class JsonForScrapProcess
    {
        public List<ViewScrapProcessList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPRDPlan
    {
        public List<ViewSPLH_PRDPlanDetailsList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPRDScrap
    {
        public List<ViewProductionScrapList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
