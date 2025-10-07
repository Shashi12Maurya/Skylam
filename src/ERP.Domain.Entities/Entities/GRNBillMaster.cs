using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class GRNBillMaster
    {
        public long GRNBillID { get; set; }
        public string BillNo { get; set; }
        public double BillValue { get; set; }
        public DateTime BillDate { get; set; }
        public string Remark { get; set; }
        public string File { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public DateTime EntryDate { get; set; }
        public long SupplierID { get; set; }
        public virtual ICollection<GRNBillChild> GRNBillChild { get; set; }
    }
}
