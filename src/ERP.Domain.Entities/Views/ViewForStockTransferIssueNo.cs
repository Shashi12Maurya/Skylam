using System;

namespace ERP.Domain.Entities
{
    public partial class ViewForStockTransferIssueNo
    {
        public long StockTransferIssueId { get; set; }
        public string StockTransferIssueNo { get; set; }
        public DateTime StockTransferIssueDate { get; set; }
        public long IssueBranchId { get; set; }
        public long IssueToBranchId { get; set; }
    }
}
