using System;

namespace ERP.Domain.Entities
{
    public class ViewSalesMenMonthly
    {
        public long OrderMasterID { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public double NetAmount { get; set; }
        public long FactoryId { get; set; }
        public string FactoryName { get; set; }
        public int SalesPersonId { get; set; }
        public int OrderYear { get; set; }
        public int OrderMonth { get; set; }
        public string SalesPersonName { get; set; }
        public string OrderMonthName { get; set; }
    
    }

}
