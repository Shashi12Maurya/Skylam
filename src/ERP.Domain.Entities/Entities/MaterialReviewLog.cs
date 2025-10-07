using System;

namespace ERP.Domain.Entities
{
    public partial class MaterialReviewLog
    {
        public long MatRewlogId { get; set; }
        public long CostingId { get; set; }

        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public int ReviewStatus { get; set; }

    }
}
