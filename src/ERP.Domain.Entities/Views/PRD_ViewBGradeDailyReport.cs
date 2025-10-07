using System;

namespace ERP.Domain.Entities
{
    public partial class PRD_ViewBGradeDailyReport
    {
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string ErrorCode { get; set; }
        public long ErrorCodeId { get; set; }
        public int Quantity { get; set; }
        public string GradeCode { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public string  CName { get; set; }
        public string AddressOffice { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
