using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class ProductPOSearch : DataTablesSearchOptions
    {
        public long ProductPOId { get; set; }
        public long OrderMasterId { get; set; }
        public long BranchId { get; set; }
        public long SupplierId { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }
    }
    
    public class JsonForProductPOList
    {
        public List<ViewProductPO> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}

