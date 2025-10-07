using System;

namespace ERP.Domain.Entities
{
    public partial class ViewFolderCartonForPrint
    {
        public long CartonChildId { get; set; }
        public long CartonId { get; set; }
        public string QRCode { get; set; }
        public int ScanUserId { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public string BatchNo { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public long ProductId { get; set; }
        public string Name { get; set; }
        public int QRDispatchStatus { get; set; }
        public int SourceOfQR { get; set; }
        public long PRDId { get; set; }//carton id
        public string LoadId { get; set; }
    }
}
