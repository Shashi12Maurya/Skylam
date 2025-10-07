using System;

namespace ERP.Domain.Entities
{
    public partial class ProductComponentStock
    {
        public int ComponentStockID { get; set; }
        public int ComponentID { get; set; }
        public double Stock { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int StoreId { get; set; }
        public long FitemId { get; set; }
    }
}
