using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class ProductionWorkingSearch : DataTablesSearchOptions
    {
        public long DepartmentId { get; set; }
        public long FitemID { get; set; }
        public string EntryNo { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime FromDate { set; get; }
        public int ChkDateToInt { get; set; }
        public DateTime ToDate { set; get; }
        public int UserId { get; set; }
        public int Comp_Id { get; set; }
        public long RitemId { get; set; }
        public int StoreId { set; get; }
    }
    public class JsonForProductionWorking
    {
        public List<ViewDailyProductionWorking> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
    public class JsonForCurrentRMStockOnDepartment
    {
        public List<ViewRMDepartmentWiseStock> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
