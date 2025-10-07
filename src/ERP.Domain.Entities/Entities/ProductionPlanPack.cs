using System;

namespace ERP.Domain.Entities
{
    public partial class ProductionPlanPack
    {
        public long ProductionPlanPackId { get; set; }
        public long ProductionPlanId { get; set; }
        public long PackMasterId { get; set; }
        public long PackChildId { get; set; }
        public long RItemId { get; set; }
        public long ThicknessId { get; set; }
        public long FinishId { get; set; }
        public int Quantity { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
