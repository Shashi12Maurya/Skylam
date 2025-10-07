using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOTracking
    {
        public long POTrackingId { get; set; }
        public long SupplierId { get; set; }
        public long POId { get; set; }
        public int POTransitTagId { get; set; }
        public DateTime POTrackingDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string Remark { get; set; }
        public int UserId { get; set; }
        public string SupplierName { get; set; }
        public string PONO { get; set; }
        public string POTransitTagName { get; set; }
        public string UserName { get; set; }
    }
}
