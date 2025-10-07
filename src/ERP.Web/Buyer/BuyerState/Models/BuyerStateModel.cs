using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.BuyerState.Models
{
    public class BuyerStateModel
    {
        public int BuyerStateId { get; set; }
        public string BuyerStateName { get; set; }
        public string BuyerStateCode { get; set; }
        public int BuyerCountryId { get; set; }
        public string BuyerCountryName { get; set; }
        public SelectList BuyerCountryList { set; get; }
    }
}