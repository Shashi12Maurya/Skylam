using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class IssueComponentToNickelSearch : DataTablesSearchOptions
    {
        public long CompToNickelID { get; set; }
        public string CompToNickelNo { get; set; }
        public long CompToNickelSNo { get; set; }
        public DateTime CompToNickelDate { get; set; }
        public long FromDepartmentID { get; set; }
        public long ToDepartmentID { get; set; }
        public long BranchId { get; set; }
        public int FromStoreID { get; set; }
        public int ToStoreID { get; set; }
        public string IssueTo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime FromDate { set; get; }
        public DateTime ToDate { set; get; }
        public bool Chkfromdate { get; set; }
        public bool Chktodate { get; set; }
        public int ChkDateFromInt { get; set; }
        public int ChkDateToInt { get; set; }
    }
    public class JsonIssueComponentToNickel
    {
        public List<ViewIssueComponentToNickelMaster> data { get; set; }
        public long recordsFiltered { get; set; }
        public long recordsTotal { get; set; }
    }
}
