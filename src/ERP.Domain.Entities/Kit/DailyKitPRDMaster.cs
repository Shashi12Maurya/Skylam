using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class DailyKitPRDMaster
    {
        public long DailyKitPRDMasterID { get; set; }
        public long KitMasterID { get; set; }
        public long NoOfKit { get; set; }
        public DateTime DailyKitPRDDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<DailyKitPRDChild> DailyKitPRDChild { get; set; }
 
    }
}
