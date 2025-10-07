namespace ERP.Domain.Entities
{
    public partial class ViewBuyerCityDetails
    {
        public int BuyerCountryId { get; set; }
        public string BuyerCountryName { get; set; }
        public int BuyerStateId { get; set; }
        public string BuyerStateCode { get; set; }
        public string BuyerStateName { get; set; }
        public int BuyerCityId { get; set; }
        public string BuyerCityName { get; set; }
    }
}
