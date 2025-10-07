using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public partial class ProductGRNQRLog
    {
        public long ProductGRNQRLogId { get; set; }
        public long ProductGRNChildId { get; set; }
        public long RackID { get; set; }
        public long ProductGRNId { get; set; }
        public long ProductPOChildId { get; set; }
        public double GRNQty { get; set; }
        public long SNo { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public long FItemId { get; set; }
        public int TaxId { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
