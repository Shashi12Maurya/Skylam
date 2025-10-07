using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class DispatchSearch : DataTablesSearchOptions
    {
        public long BuyerId { get; set; }
        public string OrderNo { get; set; }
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
        public int DispatchStatusId { get; set; }
        public int ThicknessId { get; set; }
        public long ItemCodeId { get; set; }
        public long MasterFinishId { get; set; }
        public string MasterCode { get; set; }
        public string MasterFinish { get; set; }
        public int FactoryId { get; set; }
        public long DispatchMasterId { get; set; }
        public int ChkDispatchCompleteDateFromInt { get; set; }
        public int ChkDispatchCompleteDateToInt { get; set; }
        public DateTime DispatchCompleteDateFrom { set; get; }
        public DateTime DispatchCompleteDateTo { set; get; }
    }

    public class JsonForDispatchList
    {
        public List<ViewDispatchMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForDispatchReportArticleWise
    {
        public List<ViewDispatchProductList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForReceiveOrder
    {
        public List<ViewReceiveOrderDetailsList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForDispatchCompleteReportArticleWise
    {
        public List<ViewDispatchCompleteProduct> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
