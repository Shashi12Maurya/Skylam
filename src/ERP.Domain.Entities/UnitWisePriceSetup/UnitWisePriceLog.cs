using System;

namespace ERP.Domain.Entities
{
    public partial class UnitWisePriceSetupLog
    {
        public long UnitWisePriceSetupLogId { get; set; }
        public long SubCategoryId { get; set; }
        public long UnitLocationId { get; set; }
        public double? Price { get; set; }
        public DateTime EffectedDate { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
