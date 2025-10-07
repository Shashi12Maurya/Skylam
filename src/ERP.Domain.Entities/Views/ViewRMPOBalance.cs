using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRMPOBalance
    {

        public int IC { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public double POBalanceQty { get; set; }
    }
}
