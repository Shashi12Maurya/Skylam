using System;

namespace ERP.Domain.Entities
{
    public partial class FolderCartonChild
    {
        public long CartonChildId { get; set; }
        public long CartonId { get; set; }
        public string QRCode { get; set; }
        public int ScanUserId { get; set; }
        public DateTime QRScanDateTime { get; set; }
        public FolderCartonMaster FolderCartonMaster { get; set; }
    }

}
