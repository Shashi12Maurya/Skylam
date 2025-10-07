using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class ProductGRNSearch : DataTablesSearchOptions
    {
        public long SupplierId { get; set; }
        public string ProductGRNNo { get; set; }
        public string ChallanNo { get; set; }
        public string BillNo { get; set; }
        public string ProductPONo { get; set; }
        public string ProductName { get; set; }
        public int ChkGRNDateFromInt { get; set; }
        public DateTime GRNDateFrom { set; get; }
        public int ChkGRNDateToInt { get; set; }
        public DateTime GRNDateTo { set; get; }
        public long ProductPOGRNId { get; set; }
        public long OrderId { get; set; }
        public long BranchId { get; set; }
        public long FItemCategory_ID { set; get; }
        public long FItemSubCategory_ID { set; get; }
        public long FItemId { get; set; }
    }
    public class JsonForProductGRN
    {
        public List<ViewProductGRNList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
