using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ProductHSNDetails
    {
        public int ProductHSNId { get; set; }
        public int ProductTaxId { get; set; }
        public string ProductHSNCode { get; set; }
        public string  Remark { get; set; }
    }
}
