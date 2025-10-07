using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class OperationCostSearch : DataTablesSearchOptions
    {
        public long OperationCostID { set; get; }
        public long ProductID { set; get; }
        public int ComponentID { get; set; }
        public int ProcessID { get; set; }
        public long BranchID { get; set; }
        public int UserID { get; set; }
        public long BelongTo { get; set; }
        public int MasterBelongTo { get; set; }
        public DateTime FromDate { set; get; }   
        public DateTime ToDate { set; get; }
        public bool Chkfromdate { get; set; }
        public bool Chktodate { get; set; }
        public int ChkDateFromInt { get; set; }
        public int ChkDateToInt { get; set; }
    }
    public class JsonForOperationCost
    {
        public List<ViewOperationCostForProductList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
