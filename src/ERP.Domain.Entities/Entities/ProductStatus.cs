using System;

namespace ERP.Domain.Entities
{
    public partial class ProductStatus
    {
        public int ProductStatusId { get; set; }
        public string ProductStatusName { get; set; }
        public string Remark { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
