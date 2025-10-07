using System;

namespace ERP.Domain.Entities
{
    public partial class INV_ViewProductDetails
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public int HSNId { get; set; }
        public string ProductHSNCode { get; set; }
        public int ProductTaxId { get; set; }
        public string ProductTaxName { get; set; }
        public double ProductTaxPer { get; set; }
        public string ProductTaxFullName { get; set; }
        public string USName { get; set; }

    }
}
