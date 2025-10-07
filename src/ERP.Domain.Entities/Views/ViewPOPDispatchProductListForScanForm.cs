using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPOPDispatchProductListForScanForm
    {
        public long POPDispatchMasterId { get; set; }
        public int Quantity { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string GradeCode { get; set; }
        public int POPDispatchCompleteStatus { get; set; }
        public string POPDispatchNo { get; set; }
    }
}