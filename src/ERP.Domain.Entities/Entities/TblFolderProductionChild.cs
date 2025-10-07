using System;

namespace ERP.Domain.Entities
{
    public partial class TblFolderProductionChild
    {
        public long FolderProductionChildId { get; set; }
        public long FolderProductionId { get; set; }
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public string QRCode { get; set; }
        public DateTime FolderProductionEntryDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }
        public string GradeCode { get; set; }
        public string LoadId { get; set; }
        public int SNo { get; set; }
        public int QRDispatchStatus { get; set; }
        public int VerifiedBy { get; set; }
        public DateTime VerifiedDate { get; set; }
        public long BatchSNo { get; set; }
        public string BatchPrefix { get; set; }
        public int SourceOfQR { get; set; }// 1 FOR OP , 2 FOR Return,3 FOR ERP PRD , 4 FOR Daily QC , 5 For Folder PRD ,  6 For EdgeBand PRD
        public long ProductFromId { get; set; }
        public virtual TblFolderProduction TblFolderProduction { get; set; }
    }
}
