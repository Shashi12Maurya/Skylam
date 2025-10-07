using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOGateEntryMasterList
    {
        public long POGateEntryMasterId { get; set; }
        public DateTime POGateEntryDate { get; set; }
        public string POGateEntryNO { get; set; }
        public int SerialNo { get; set; }
        public DateTime EntryDateTime { get; set; }
        public long SupplierId { get; set; }
        public string DriverName { get; set; }
        public string VechileNO { get; set; }
        public string MobileNo { get; set; }
        public string Remark { get; set; }
        public long POIDS { get; set; }
        public string PONOS { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string SupplierName { get; set; }
        public int NoOfFiles { get; set; }
        public long POID { get; set; }
        public string UserName { get; set; }
    }
}
