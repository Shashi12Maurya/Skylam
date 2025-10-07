using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerWisePriceSetupLog
    {
        public long BuyerWisePriceSetupLogId { get; set; }
        public int UnitLocationId { get; set; }
        public long BuyerId { get; set; }
        public long SubCategoryId { get; set; }
        public double DefaultPrice { get; set; }
        public double OldPrice { get; set; }
        public double NewPrice { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public int Discount { get; set; }
    }
}
