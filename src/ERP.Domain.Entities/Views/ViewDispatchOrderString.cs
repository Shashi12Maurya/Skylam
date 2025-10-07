using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDispatchOrderString
    {
        public long DispatchMasterId { get; set; }
        public string Orders { get; set; }
    }
}
