using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class ComponentStockSearch : DataTablesSearchOptions
    {
        public long FItemId { get; set; }
        public int StoreId { set; get; }
        public DateTime FromDate { set; get; }   
        public DateTime ToDate { set; get; }
        public bool Chkfromdate { get; set; }
        public bool Chktodate { get; set; }
        public int ChkDateFromInt { get; set; }
        public int ChkDateToInt { get; set; }
        public int CompId { get; set; }
    }
    public class JsonForComponentStock
    {
        public List<ViewProductComponentStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForComponentOpeningStock
    {
        public List<ViewProductComponentOpeningStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
