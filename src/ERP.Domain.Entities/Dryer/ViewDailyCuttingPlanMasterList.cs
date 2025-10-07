using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewDailyCuttingPlanMasterList
    {
        public long DailyCuttingEntryMasterId { get; set; }
        public DateTime DailyCuttingEntryDate { get; set; }
        public int ShiftId { get; set; }
        public string Remark { get; set; }
        public string CuttingEntryNo { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public string KraftPaperCuttingPlanNo { get; set; }

        public string ShiftName { get; set; }
        public double TotalNoOfCutting { get; set; }
        public double TotalNoOfRole { get; set; }
        public double TotalWeight { get; set; }
        public int SNo { get; set; }
        public long KraftPaperCuttingPlanMasterId { get; set; }
    }
}
