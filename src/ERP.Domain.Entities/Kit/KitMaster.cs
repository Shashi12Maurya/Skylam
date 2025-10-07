using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class KitMaster
    {
        public long KitMasterID { get; set; }
        public string KitName { get; set; }
        public string Remark { get; set; }
        public string KitCode { get; set; }
        public long FItemId { set; get; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public virtual ICollection<KitChild> KitChild { get; set; }
 
    }
}
