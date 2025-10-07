using System;

namespace ERP.Domain.Entities
{
    public partial class ProductOpStockDetails
    {
        public long ProductOpStockId { get; set; }
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public string QRCode { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }

        // new fields on 03/Aug
        public string GradeCode { get; set; }
        public string PRDQR { get; set; }
        public string Presss { get; set; }
        public string LoadId { get; set; }
        public int Delite { get; set; }
        public int SNo { get; set; }
        public string Reason { get; set; }
        public int QRDispatchStatus { get; set; }
        public int VerifiedBy { get; set; }
        public DateTime VerifiedDate { get; set; }
        public long ErrorCodeId { get; set; }
        public long BatchSNo { get; set; }
        public string BatchPrefix { get; set; }
        public long PRDId { get; set; }
        public int SourceOfQR { get; set; }// 1 FOR OP , 2 FOR Return,3 FOR ERP PRD , 4 FOR Daily QC
        public long OrderMasterId { get; set; }
        public long ProductionPlanChildId { get; set; }
    }

    public partial class ProductMoveAwayLog
    {
        public long ProductMoveAwayLogId { get; set; }
        public string QRCode { get; set; }
        public long OldRackId { get; set; }
        public long NewRackId { get; set; }
        public DateTime MoveAwayTime { get; set; }
        public int UserId { get; set; }
    }
}
