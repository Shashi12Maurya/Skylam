using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class BuyerStateDetails
    {
        public BuyerStateDetails()
        {
            BuyerCityDetails = new HashSet<BuyerCityDetails>();
        }

        public int BuyerStateId { get; set; }
        public string BuyerStateName { get; set; }
        public string BuyerStateCode { get; set; }
        public int BuyerCountryId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }

        public virtual BuyerCountryDetails BuyerCountry { get; set; }

        public virtual ICollection<BuyerCityDetails> BuyerCityDetails { get; set; }
    }
}
