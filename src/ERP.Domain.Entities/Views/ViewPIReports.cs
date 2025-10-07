using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPIReports
    {
        public long PIMasterId { get; set; }
        public string PINo { get; set; }
        public DateTime PIDate { get; set; }
        public long BuyerID { get; set; }

        public string BuyerCode { get; set; }

        public string ModeOfShipment { get; set; }

        public string OrderNo { get; set; }
        public long OrderId { get; set; }



    }
}
