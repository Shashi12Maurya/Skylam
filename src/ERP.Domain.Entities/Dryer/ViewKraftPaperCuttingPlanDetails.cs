using System;

namespace ERP.Domain.Entities
{
    public partial class ViewKraftPaperCuttingPlanDetails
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
        public int SNo { get; set; }
        public int DryerTypeId { get; set; }
        public string ShiftName { get; set; }
        public string DryerType { get; set; }
        public long KraftPaperCuttingPlanChildId { get; set; }
        public long KraftPaperId { get; set; }
        public int NoOfRole { get; set; }

        public string KraftPaperName { get; set; }
        public string KraftPaperCode { get; set; }

    }
}
