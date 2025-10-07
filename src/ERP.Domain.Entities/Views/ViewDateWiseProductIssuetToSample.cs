using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDateWiseProductIssuetToSample
    {
        public DateTime ProductIssuetToSampleDate { get; set; }
        public long ProductId { get; set; }
        public string Code { get; set; }
        public int Quantity { get; set; }
        public int IssueType { get; set; }

    }
}
