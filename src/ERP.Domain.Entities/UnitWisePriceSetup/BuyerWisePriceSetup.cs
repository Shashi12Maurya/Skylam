using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerWisePriceSetup
    {
        public long BuyerWisePriceSetupId { get; set; }
        public int UnitLocationId { get; set; }
        public long BuyerId { get; set; }
        public long SubCategoryId { get; set; }
        public double DefaultPrice { get; set; }
        public double OldPrice { get; set; }
        public double NewPrice { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public int UserId { get; set; }
        public double DiscountPrice { get; set; }
    }
}
