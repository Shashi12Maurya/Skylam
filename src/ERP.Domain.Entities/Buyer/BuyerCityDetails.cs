using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerCityDetails
    {
        public int BuyerCityId { get; set; }
        public string BuyerCityName { get; set; }
        public int BuyerStateId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }

        public virtual BuyerStateDetails BuyerState { get; set; }
    }
}
