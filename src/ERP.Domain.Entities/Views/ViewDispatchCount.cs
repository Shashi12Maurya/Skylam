using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchCount
    {
        public long DispatchMasterId { get; set; }
        public int TotalQty { get; set; }
    }
}
