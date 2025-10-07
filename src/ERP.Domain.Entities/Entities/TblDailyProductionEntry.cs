using System;

namespace ERP.Domain.Entities
{
    public partial class TblDailyProductionEntry
    {
        public long DailyProductionEntryID { get; set; }
        public long DepartmentID { get; set; }
        public long FitemID { get; set; }
        public string EntryNo { get; set; }
        public DateTime ProductionEntryDate { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int SerialNo { get; set; }
        public int ComponentID { get; set; }
        public int Qty { get; set; }
        public long RitemId { get; set; }
        public double Weight { get; set; }
        public double TotalWeight { get; set; }
    }
}
