using System;

namespace ERP.Domain.Entities
{
    public partial class ViewIssueComponentToNickelChild
    {
        public string CompToNickelNo { get; set; }
        public long CompToNickelSNo { get; set; }
        public DateTime CompToNickelDate { get; set; }
        public long BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string IssueTo { get; set; }
        public long FromDepartmentID { get; set; }
        public string FromDepartmentName { get; set; }
        public long ToDepartmentID { get; set; }
        public string ToDepartmentName { get; set; }
        public int FromStoreID { get; set; }
        public string FromStoreName { get; set; }
        public int ToStoreID { get; set; }
        public string ToStoreName { get; set; }
        public long CompToNickelChildID { get; set; }
        public long CompToNickelID { get; set; }
        public long FitemID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int ComponentID { get; set; }
        public string Comp_Name { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int Qty { get; set; }
        public double Weight { get; set; }
        public int SNo { get; set; }
    }
}
