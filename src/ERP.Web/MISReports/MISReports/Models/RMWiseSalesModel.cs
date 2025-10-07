using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERP.Web.Areas.RMWiseSales.Models
{
    public class RMWiseSalesModel
    {
        

        [Display(Name = "Factory")]
        public long FactoryId { get; set; }
        public SelectList FactoryList { set; get; }


        [Display(Name = "Sales Men")]
        public int SalesPersonId { get; set; }
        public SelectList SalesMenList { get; set; }


        public SelectList PartyList { set; get; }

        [Display(Name = "Buyer")]
        public long BuyerId { get; set; }

        [Display(Name = "Order From")]
        public DateTime OrderdateFrom { set; get; }
        [Display(Name = "Order To")]
        public DateTime OrderDateTo { set; get; }

        public bool Chkorderdatefrom { get; set; }
        public int ChkOrderDateFromInt { get; set; }
        public bool Chkorderdateto { get; set; }
        [Display(Name = "Delivery From")]
        public DateTime DeliveryDateFrom { set; get; }
        [Display(Name = "Delivery To")]
        public DateTime DeliveryDateTo { set; get; }
        [Display(Name = "Dispatch Status")]
        public int DispatchStatusId { set; get; }
        public SelectList DispatchStatusList { set; get; }

    }
  
}