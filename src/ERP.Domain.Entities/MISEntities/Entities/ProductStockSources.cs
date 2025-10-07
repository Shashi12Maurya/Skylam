using System;

namespace ERP.Domain.Entities
{
    public partial class ProductStockSources
    {
        public int Id { get; set; }
        public string DbName { get; set; }
        public string DisplayName { get; set; }
        public bool IsActive { get; set; }
    }
}
