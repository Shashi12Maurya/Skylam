using System;

namespace ERP.Domain.Entities
{
    public partial class ViewQCSummaryDateGradeWise
    {
        public DateTime ProductOpStockEntryDate { get; set; }
        public int Quantity { get; set; }
        public string GradeCode { get; set; }

        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
    }
}
