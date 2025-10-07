using System;

namespace ERP.Domain.Entities
{
    public partial class ProductPOChild
    {
        public long ProductPOChildId { get; set; }
        public long ProductPOId { get; set; }
        public long FItemId { get; set; }
        public double ProductPOQty { get; set; }
        public double ProductPORate { get; set; }
        public double ProductPOAmount { get; set; }
        public int TaxId { get; set; }
        public string HSNCode { get; set; }
        public double IGSTPer { get; set; }
        public double IGSTAmt { get; set; }
        public double CGSTPer { get; set; }
        public double CGSTAmt { get; set; }
        public double SGSTPer { get; set; }
        public double SGSTAmt { get; set; }
        public double AmtAfterTax { get; set; }
        public virtual ProductPOMaster ProductPOMaster { get; set; }
    }

}
