using System;

namespace ERP.Domain.Entities
{
    public partial class ViewQCSummaryDateWise
    {
        public DateTime ProductOpStockEntryDate { get; set; }
        public int Quantity { get; set; }
        public string THName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string MFName { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
    }
}
