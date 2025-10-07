using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblDryerDailyEntryMaster
    {
        public long DryerDailyEnteryMasterId { get; set; }
        public DateTime DryerDailyEnteryDate { get; set; }
        public int ShiftId { get; set; }
        public string Remark { get; set; }
		public string DryerEnteryNo { get; set; }
		public int UserId { get; set; }
        public string SessionYear { get; set; } 
        public DateTime EntryDate { get; set; }
        public virtual ICollection<TblDryerDailyEntryChild> TblDryerDailyEntryChild { get; set; }
		public int SNo { get; set; }
        public long DryerPlanMasterId { get; set; }
        public int DryerTypeId { get; set; }

    }
}
