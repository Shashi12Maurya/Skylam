using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchForReceiveOrder
    {
        public long DispatchMasterId { get; set; }
        public string QRCode { get; set; }
        public int Quantity { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; }
        public int ScanUserId { get; set; }
        public string UserName { get; set; }
        public long DispatchChildId { get; set; }
        public string DispatchNo { get; set; }
        public long OrderMasterId { get; set; }
        public int DispatchCompleteStatus { get; set; }
        public string OrderNo { get; set; }
        public string BatchNo { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public DateTime VerifiedDate { get; set; }
        public string PRDQR { get; set; }
        public string Presss { get; set; }
        public int Delite { get; set; }
        public int SNo { get; set; }
        public string Reason { get; set; }
        public int VerifiedBy { get; set; }
        public long ErrorCodeId { get; set; }
        public long BatchSNo { get; set; }
        public string BatchPrefix { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }
        public int Verify { get; set; }
        public int CancelStatus { get; set; }
        public long NumericItemCode { get; set; }
        public int FinishId { get; set; }
        public int FinishDisplayLevel { get; set; }
    }
}
