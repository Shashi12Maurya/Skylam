using System;

namespace ERP.Domain.Entities
{
    public partial class UnitWisePriceSetup
    {
        public long UnitWisePriceSetupId { get; set; }
        public int UnitLocationId { get; set; }
        public long SubCategoryId { get; set; }
        public double? Price { get; set; }
        public int UserId { get; set; }
        public DateTime EffectedDate { get; set; }
    }
}
