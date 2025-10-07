using System;

namespace ERP.Domain.Entities
{
    public partial class ViewUnitWiseWithBuyerWisePrices
    {
        public long UnitWisePriceSetupId { get; set; }
        public int UnitLocationId { get; set; }
        public long ProductSubCategoryID { get; set; }        
        public double DefaultPrice { get; set; }
        public DateTime EffectedDate { get; set; }
        public string UnitLocationName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long BuyerWisePriceSetupId { get; set; }
        public int BuyerUnitLocationId { get; set; }
        public long BuyerId { get; set; }
        public string BuyerName { get; set; }
        public double OldPrice { get; set; }
        public double BuyerPrice { get; set; }
        public DateTime BuyerEffectiveFrom { get; set; }         
       
    }
}
