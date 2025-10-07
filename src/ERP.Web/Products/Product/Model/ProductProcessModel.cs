using System;

namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductProcessModel
    {
        public long ProductProcessID { get; set; }
        public long FitemId { get; set; }
        public long ProcessID { get; set; }
        public string ProcessName { get; set; }
        public bool Selected { get; set; }
        public int SNo { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public string ProductCode { get; set; }
    }
}
