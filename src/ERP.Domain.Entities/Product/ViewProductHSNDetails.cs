using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewProductHSNDetails
    {
        public int ProductTaxId { get; set; }
        public string ProductTaxName { get; set; }
        public double ProductTaxPer { get; set; }
        public string ProductTaxFullName { get; set; }
        public int ProductHSNId { get; set; }
        public string ProductHSNCode { get; set; }
        public string Remark { get; set; }
    }
}
