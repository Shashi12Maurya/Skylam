using System;
namespace ERP.Domain.Entities
{
    public partial class ViewBuyerStateDetails
    {
        public int BuyerCountryId { get; set; }
        public string BuyerCountryName { get; set; }
        public int BuyerStateId { get; set; }
        public string BuyerStateCode { get; set; }
        public string BuyerStateName { get; set; }
    }
}
