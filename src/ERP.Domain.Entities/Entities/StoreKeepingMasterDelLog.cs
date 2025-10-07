using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_StoreKeepingMaster
    {
        public long StoreKeepingID { get; set; }
        public long GRNID { get; set; }
        public string StoreKeepingNO { get; set; }
        public DateTime StoreKeepingDate { get; set; }
        public string StoreKeepingBY { get; set; }
        public string Remark { get; set; }
        public long StoreKeepingSerial { get; set; }
        public int ReadForReserve { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime DelDate { get; set; }
        public int DelUserId { get; set; }
    }
}
