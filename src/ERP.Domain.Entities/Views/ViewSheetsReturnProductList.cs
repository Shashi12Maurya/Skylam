using System;

namespace ERP.Domain.Entities
{
    public partial class ViewSheetsReturnProductList
    {
        public string Code { get; set; }
        public long SheetsReturnId { get; set; }
        public string SheetsReturnNo { get; set; }
        public long SheetsReturnSNo { get; set; }
        public int SheetsReturnStatus { get; set; }
        public long ProductId { get; set; }
        public string Name { get; set; }
        //public string QRCode { get; set; }
        public string GradeCode { get; set; }
        public int ReturnQty { get; set; }

    }
}
