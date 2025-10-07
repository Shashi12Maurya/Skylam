using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ProductTaxDetails
    {
        public int ProductTaxId { get; set; }
        public string ProductTaxName { get; set; }
        public double ProductTaxPer { get; set; }
        public string ProductTaxFullName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
