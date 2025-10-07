using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class POGateEntryMaster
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
        public virtual ICollection<POGateEntryChild> POGateEntryChild { get; set; }
        public virtual ICollection<POGateEntryFile> POGateEntryFile { get; set; }
    }
}
