using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ScrapProcessMaster
    {
        public long ScrapProcessMasterID { get; set; }
        public long ShiftId { get; set; }
        public string ScrapProcessNo { get; set; }
        public DateTime ScrapProcessDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }

        public virtual ICollection<ScrapProcessChild> ScrapProcessChild { get; set; }
        public int SNo { get; set; }
   
    }
}
