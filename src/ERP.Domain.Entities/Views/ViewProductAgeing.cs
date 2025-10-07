using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductAgeing
    {
       public string Code { get; set; }
        public long FitemId { get; set; }
        public int Quantity { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public string BatchNo { get; set; }
        public string VoucherNO { get; set; }
        public int DaysSinceEntry {  get; set; }




    }
}
