using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public partial class DelLog_RMSaleChild
    {
        public long RMSaleChildId { get; set; }
        public long RMSaleMasterId { get; set; }
        public long RItemId { get; set; }
        public long SupplierId { get; set; }
        public long RackId { get; set; }
        public string LotNo { get; set; }
        public string HSNCode { get; set; }
        public double RMSaleQty { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public double IGSTAmt { get; set; }
        public double SGSTAmt { get; set; }
        public double CGSTAmt { get; set; }
        public double AmountAfterTax { get; set; }
        public int Tax { get; set; }

        public int DelUserId { get; set; }
        public DateTime DelDate { get; set; }
    }

}
