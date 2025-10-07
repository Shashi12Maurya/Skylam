using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RMSearch : DataTablesSearchOptions
    {
        public long RMCategory_ID { get; set; }
        public long RMSubCategory_ID { get; set; }
        public long RItemId { get; set; }
        public string RMCode { get; set; }
        public string RMName { get; set; }
        public string RMDescription { get; set; }
        public int Color_ID { get; set; }
        public string Color { get; set; }
        public int RMBrandId { get; set; }
        public string RMBrandName { get; set; }
        public string RMBrandCode { get; set; }
        public string Finish { get; set; }
        public string Thickness { get; set; }
        public string SizeName { get; set; }
        public DateTime RMUpdateOn { get; set; }
        public int ChkRMUpdateOnInt { get; set; }
        public DateTime RMReviewOn { get; set; }
        public int ChkRMReviewOnInt { get; set; }
        public int ChkCreateDateFromInt { get; set; }
        public DateTime CreateDateFrom { set; get; }
        public int ChkCreateDateToInt { get; set; }
        public DateTime CreateDateTo { set; get; }
        public DateTime RMStockDate { set; get; }
        public int StockFilterId { get; set; }
        public int StoreId { get; set; }
        public string RackNo { get; set; }

        public long SupplierId { get; set; }
        public int BranchId { get; set; }
        public int Days { get; set; }
        public int SFG { get; set; }
        public long RackId { get; set; }
        public string LotNo { get; set; }
        public int NoOfDays { get; set; }
        public DateTime PastDate { get; set; }
        public string ErrorCode { get; set; }
    }
    public class JsonForRM
    {
        public List<ViewRMList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProduct
    {
        public List<ViewShowCosting> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForProductSize
    {
        public List<ViewShowRMSizeCosting> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

}
