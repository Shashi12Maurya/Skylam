using System;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.SaleOrder.Models
{
    public class OrderShippingModel
    {
        public long OrderShippingID { get; set; }
        public long Order_ID { get; set; }
        [Display(Name = "Order No.")]
        public string OrderNo { get; set; }
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; }
        [Display(Name = "Transport Name")]
        public string TransportName { get; set; }
        [Display(Name = "Shipping Date")]
        public DateTime ShippingDate { get; set; }
        [Display(Name = "Tracking No.")]
        public string TrackingNo { get; set; }
        [Display(Name = "Remark")]
        public string Remark { get; set; }
        public bool Edit { get; set; }
    }
}