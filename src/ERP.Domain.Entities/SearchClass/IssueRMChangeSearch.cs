using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class IssueRMChangeSearch : DataTablesSearchOptions
    {

        public long SupplierID { get; set; }
        public string IssueRMChangeNo { get; set; }
        public long BranchId { get; set; }
        public int ChkDateFromInt { get; set; }
        public DateTime DateFrom { set; get; }

        public int ChkDateToInt { get; set; }
        public DateTime DateTo { set; get; }

    }
    public class JsonForJobWorkSummay
    {
        public List<IssueRMforChangeMaster> IssueRMforChangeMaster { get; set; }
        public List<ViewJWForGRN> OrderForJobWork { get; set; }
        public List<ViewIssueRMForChange> IssueRawMaterial { get; set; }
    }
}

