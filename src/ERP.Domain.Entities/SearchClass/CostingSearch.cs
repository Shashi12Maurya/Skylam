using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class CostingSearch : DataTablesSearchOptions
    {
        public long ProductCategoryID { set; get; }
        public long ProductSubCategoryID { set; get; }
        public string Code { get; set; }
        public long BuyerID { get; set; }

        public DateTime CreationDate { get; set; }
        public int ChkCreationDateInt { get; set; }

        public int ChkUpdationDateFromInt { get; set; }
        public DateTime UpdationDateFrom { set; get; }

        public int ChkUpdationDateToInt { get; set; }
        public DateTime UpdationDateTo { set; get; }

        public long OrderMasterId { get; set; }
        public long RitemId { get; set; }


        public long CostingID { get; set; }
        public long UpdateRItemID { get; set; }

        public int SizeId { get; set; }
        public long ReviewID { get; set; }
    }

    public class JsonForCostingMaterial
    {
        public List<ViewCostingList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }

    public class JsonForCostingPending
    {
        public List<ViewCostingPendingReport> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
