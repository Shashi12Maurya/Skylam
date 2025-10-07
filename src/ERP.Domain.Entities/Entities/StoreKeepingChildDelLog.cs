using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_StoreKeepingChild
    {
        public long StoreKeepingChildID { get; set; }
        public long StoreKeepingID { get; set; }
        public long GRNChildID { get; set; }
        public long RitemID { get; set; }
        public long RackID { get; set; }
        public double StoreKeepingQty { get; set; }
        public double Side { get; set; }
        public int SNo { get; set; }
        public long SupplierID { get; set; }
        public string LotNo { get; set; }
        public DateTime DelDate { get; set; }
        public int DelUserId { get; set; }
    }
}
