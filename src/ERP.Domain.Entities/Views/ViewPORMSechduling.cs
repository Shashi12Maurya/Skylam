using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPORMSechduling
    {
        public long PORMSchedulingId { get; set; }
        public long POChildId { get; set; }
        public long RitemId { get; set; }
        public long SupplierId { get; set; }
        public long BranchId { get; set; }
        public long POID { get; set; }
        public double ScheduleQty { get; set; }
        public DateTime ScheduleDate { get; set; }
        public string Code { get; set; }
        public int SNo { get; set; }
        public string Name { get; set; }
        public string BranchCode { get; set; }
        public string SupplierName { get; set; }

    }
}
