using System;

namespace ERP.Domain.Entities
{
    public partial class ProductByQRCodeResult
    {
        public long ProductId { get; set; }
        public string GradeCode { get; set; }
        public string DbName { get; set; }
        public string DisplayName { get; set; }
    }

}
