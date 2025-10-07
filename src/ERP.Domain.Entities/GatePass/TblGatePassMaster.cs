using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblGatePassMaster
    {
        public long GatePassMasterID { get; set; }
        public int GatePassSerial { get; set; }
        public string GatePassNo { get; set; }
        public long SupplierId { get; set; }
        public string VehicleNo { get; set; }
        public DateTime GatePassDate { get; set; }
        public DateTime GatePassTime { get; set; }
        public string Name { get; set; }
        public string CheckedBy { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public int GatePassType { get; set; }
        public string ToName { get; set; }
        public int IsManualEntry { get; set; }
        public virtual ICollection<TblGatePassChild> TblGatePassChild { get; set; }
    }
}
