using System;

namespace ERP.Domain.Entities
{
    public partial class ViewUnitWisePriceSetup
    {
        public long SubCategoryId { get; set; }
        public string ProductSubCategoryName { get; set; }
        public int UnitLocationId { get; set; }
        public string UnitLocationName { get; set; }
        public double Price { get; set; }
        public DateTime EffectedDate { get; set; }
    }
}
