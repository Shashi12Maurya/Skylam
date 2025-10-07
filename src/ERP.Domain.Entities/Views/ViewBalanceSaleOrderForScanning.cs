using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanceSaleOrderForScanning
    {
        public long OrderMasterID { get; set; }
        public long FitemId { get; set; }
        public int OrderQty { get; set; }
        public int ScanQty { get; set; }
        public int BalanceForScan { get; set; }
        public string OrderNo { get; set; }
        public string Code { get; set; }
        public long DispatchMasterId { get; set; }
        public int DispatchCompleteStatus { get; set; }
        
    }
}
