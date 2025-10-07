using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class POPDispatchSearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long RackID { set; get; }
        public int UserID { set; get; }
        public int BrandId { get; set; }
        public int FinishId { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
        public long ProductId { get; set; }
        public int POPDispatchStatusId { get; set; }
        public int ThicknessId { get; set; }
        public long ItemCodeId { get; set; }
        public long MasterFinishId { get; set; }
        public string MasterCode { get; set; }
        public string MasterFinish { get; set; }
        public int FactoryId { get; set; }
        public long POPDispatchMasterId { get; set; }
        public int ChkPOPDispatchCompleteDateFromInt { get; set; }
        public int ChkPOPDispatchCompleteDateToInt { get; set; }
        public DateTime POPDispatchCompleteDateFrom { set; get; }
        public DateTime POPDispatchCompleteDateTo { set; get; }
    }

    public class JsonForPOPDispatchList
    {
        public List<ViewPOPDispatchMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPOPDispatchReportArticleWise
    {
        public List<ViewDispatchProductList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForPOPDispatchCompleteReportArticleWise
    {
        public List<ViewDispatchCompleteProduct> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForPOPStockList
    {
        public List<ViewPOPStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
