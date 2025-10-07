using System;

namespace ERP.Domain.Entities
{
    public partial class SupplierCurrency
    {
        public long SupplierCurrencyId { get; set; }
        public long SupplierId { get; set; }
        public long CurrencyId { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public virtual SupplierDetails SupplierDetails { get; set; }

    }
}
