using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSaleOrderScanningItem
    {

        public long OrderMasterID { get; set; }
        public long FitemId { get; set; }
        public int OrderQty { get; set; }
        

    }
}
