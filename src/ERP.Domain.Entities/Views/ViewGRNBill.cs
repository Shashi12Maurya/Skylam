using System;

namespace ERP.Domain.Entities
{
    public partial class ViewGRNBill
    {
        public long GRNBillID { get; set; }
        public long GRNID { get; set; }
        public string GRNNO { get; set; }
        public long SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string BillNo { get; set; }
        public double BillValue { get; set; }
        public DateTime BillDate { get; set; }
        public string Remark { get; set; }
        public string File { get; set; }
    }
}
