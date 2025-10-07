using System;

namespace ERP.Domain.Entities
{
    public partial class TblPORMSchedulingDetails
    {
        public long PORMSchedulingId { get; set; }
        public long POChildId { get; set; }
        public long RitemId { get; set; }
        public long SupplierId { get; set; }
        public long BranchId { get; set; }
        public double ScheduleQty { get; set; }
        public DateTime ScheduleDate { get; set; }
        public int SNo { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
    }
}
