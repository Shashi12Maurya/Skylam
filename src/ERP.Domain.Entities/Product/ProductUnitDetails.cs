using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ProductUnitDetails
    {
        public int ProductUID { get; set; }
        public string ProductUName { get; set; }
        public string ProductUSName { get; set; }
        public string ProductUDesc { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
