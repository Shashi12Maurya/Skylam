using System;

namespace ERP.Domain.Entities
{
    public class ViewOrderConfirmationDaysForDash
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string BuyerCode { get; set; }
        public int NoOfDays { get; set; }

    }
}
