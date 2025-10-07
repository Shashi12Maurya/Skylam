using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblKraftPaperCuttingPlanMaster
    {
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public DateTime KraftPaperCuttingPlanDate { get; set; }
        public DateTime KraftPaperCuttingPlanForDate { get; set; }
        public int ShiftId { get; set; }
		public string Remark { get; set; }
		public string KraftPaperCuttingPlanNo { get; set; }
		public int UserId { get; set; }
        public string SessionYear { get; set; } 
        public DateTime EntryDate { get; set; }
        public virtual ICollection<TblKraftPaperCuttingPlanChild> TblKraftPaperCuttingPlanChild { get; set; }
		public int SNo { get; set; }
        public int DryerTypeId { get; set; }

    }
}
