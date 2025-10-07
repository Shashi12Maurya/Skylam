using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class RequisitionSearch : DataTablesSearchOptions
    {
        //
        public string WPRequisitionNo { get; set; }
        public long BranchId { get; set; }
        public long PlanId { get; set; }
        public int ChkCreationDateFromInt { get; set; }
        public DateTime CreationDateFrom { set; get; }

        public int ChkCreationDateToInt { get; set; }
        public DateTime CreationDateTo { set; get; }

        public int CancelStatus { get; set; }
    }

    public class JsonForRequisitionList
    {
        public List<ViewRequisitionMasterList> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
  
}
