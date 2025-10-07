using System;

namespace ERP.Domain.Entities
{
    public partial class TblDailyCuttingEntryChild
    {
        public long DailyCuttingEntryChildId { get; set; }
        public double NoOfRole { get; set; }
        public double NoOfCutting { get; set; }
        public long DailyCuttingEntryMasterId { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public long KraftPaperId { get; set; }
        public double Weight { get; set; }
        public string RoleBatchNo { get; set; }
        public int Sno { get; set; }
        public virtual TblDailyCuttingEntryMaster TblDailyCuttingEntryMaster { get; set; }
       

    }
}
