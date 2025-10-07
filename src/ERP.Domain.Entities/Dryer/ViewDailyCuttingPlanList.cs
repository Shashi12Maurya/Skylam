using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewDailyCuttingPlanList
    {
        public long DailyCuttingEntryMasterId { get; set; }
        public long DailyCuttingEntryChildId { get; set; }
        public DateTime DailyCuttingEntryDate { get; set; }
        public int ShiftId { get; set; }
        public string Remark { get; set; }
        public string CuttingEntryNo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public string KraftPaperCuttingPlanNo { get; set; }

        public string ShiftName { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
        public double NoOfRole { get; set; }
        public double NoOfCutting { get; set; }
        public long KraftPaperId { get; set; }
        public int SNo { get; set; }
        public double Weight { get; set; }
        public string KraftPaperName { get; set; }
        public string KraftPaperCode { get; set; }
        public string RoleBatchNo { get; set; }
    }
}
