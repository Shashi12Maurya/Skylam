using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionPlanQC
    {
        public long ProductionQCId { get; set; }
        public long ProductionPlanChildId { get; set; }
        public long ErrorCodeId { get; set; }
        public int BGradeQty { get; set; }
        public string SessionYear { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
    }
}
