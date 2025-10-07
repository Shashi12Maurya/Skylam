using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class TblDryerPlanMaster
    {
        public long DryerPlanMasterId { get; set; }
        public DateTime DryerPlanDate { get; set; }
        public int ShiftId { get; set; }
        public string Remark { get; set; }
		public string DryerPlanNo { get; set; }
		public int UserId { get; set; }
        public string SessionYear { get; set; } 
        public DateTime EntryDate { get; set; }
        public virtual ICollection<TblDryerPlanChild> TblDryerPlanChild { get; set; }
		public int SNo { get; set; }
		public double TotalQty { get; set; }
		public int DryerTypeId { get; set; }

	}
}
