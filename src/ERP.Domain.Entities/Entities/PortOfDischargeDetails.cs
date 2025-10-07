using System;

namespace ERP.Domain.Entities
{
    public partial class PortOfDischargeDetails
    {
        public long PortOfDischargeId { get; set; }
        public string PortOfDischargeName { get; set; }
        public string PortOfDischargeDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
