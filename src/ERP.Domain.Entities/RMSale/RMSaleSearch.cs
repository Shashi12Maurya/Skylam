using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RMSaleSearch : DataTablesSearchOptions
    {
        public long BuyerID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long SupplierId { get; set; }
        public long RItem_ID { get; set; }
        public int ChkRMSaleDateFromInt { get; set; }
        public DateTime RMSaleDateFrom { set; get; }
        public int ChkRMSaleDateToInt { get; set; }
        public DateTime PODateTo { set; get; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
        public long BranchID { get; set; }
        public DateTime RmSaleDate { get; set; }
        public string RawMaterial { get; set; }
        public long RackId { get; set; }
        public string LotNo { get; set; }
        public long RMCategory_ID { get; set; }
        public long RMSubCategory_ID { get; set; }
        public int UnitId { set; get; }

    }

    public class JsonForRMSaleList
    {
        public List<ViewRMSale> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
