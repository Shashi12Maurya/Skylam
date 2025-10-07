using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.BuyerCity.Models
{
    public class BuyerCityModel
    {
        public int BuyerCityId { get; set; }
        public string BuyerCityName { get; set; }

        public int BuyerCountryId { get; set; }
        public SelectList BuyerCountryList { set; get; }

        public int BuyerStateId { get; set; }
        public SelectList BuyerStateList { set; get; }
    }
}