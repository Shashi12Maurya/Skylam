using ERP.Domain.Entities;
using System.Collections.Generic;

namespace ERP.Web.Areas.Home.Models
{
    public class HomeModel
    {
        public List<ViewDashBoardBuyerLastOrder> ViewDashBoardBuyerLastOrder { get; set; }
        public List<ViewDashBoardOrderToBeDeliver> ViewDashBoardOrderToBeDeliver { get; set; }
    }
}