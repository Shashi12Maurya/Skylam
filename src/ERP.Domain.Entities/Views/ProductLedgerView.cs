using System;

namespace ERP.Domain.Entities
{
    public partial class ProductLedgerView
    {
        public int RecordType { get; set; }
        public string VouchNo { get; set; }
        public string BatchNo { get; set; }
        public DateTime RecordDate { get; set; }
        public int InQuantity { get; set; }
        public int OutQuantity { get; set; }
        public int Balance { get; set; }
        public string Code { get; set; }

    }
}
