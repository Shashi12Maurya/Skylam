using System;

namespace ERP.Domain.Entities
{
    public partial class ViewIssueComponentToNickle
    {
        public int ComponentStockID { get; set; }
        public int ComponentID { get; set; }
        public string Comp_Name { get; set; }
        public double Stock { get; set; }
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public DateTime EntryDate { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public double BalanceQty { get; set; }
        public double Weight { get; set; }
    }
}
