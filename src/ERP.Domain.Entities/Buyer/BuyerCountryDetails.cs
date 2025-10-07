using System;

namespace ERP.Domain.Entities
{
    public partial class BuyerCountryDetails
    {
        public int BuyerCountryId { get; set; }
        public string BuyerCountryName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserID { get; set; }
    }
}
