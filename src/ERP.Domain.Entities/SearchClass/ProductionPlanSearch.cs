using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductionPlanSearch : DataTablesSearchOptions
    {
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long PressId { get; set; }
        public long LoadNo { get; set; }
        public long PRDId { get; set; }
        public long OrderId { get; set; }
        public long ProductId { get; set; }
        public long MasterFinishId { get; set; }
        public long FinishId { get; set; }
        public long ThicknessId { get; set; }
        public int ToBePlanQty { get; set; }
        public string MasterCode { get; set; }
        public string Code { get; set; }
        public long BuyerId { set; get; }
    }

    public class JsonForProductionPlanMasterList
    {
        public List<ViewProductionPlanMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductionOrderSearch
    {
        public List<ViewBalanceOrderForProduction> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForQuartineStockList
    {
        public List<ViewQuartineStockList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }


    public class JsonForProductionPlanArticleWiseList
    {
        //public List<ViewProductionPlanDetails> data { get; set; }
        public List<ViewProductionPlanArticleWise> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
