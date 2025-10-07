using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductBrandChange
    {

        public long ProductBrandChangeId { get; set; }
        public long FromProductId { get; set; }
        public string Name { get; set; }
        public long ToProductId { get; set; }
        public string ProductName { get; set; }
        public int NumberOfSheet { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime EntryDate { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
    }
}
