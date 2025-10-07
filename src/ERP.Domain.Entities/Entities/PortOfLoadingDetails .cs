using System;

namespace ERP.Domain.Entities
{
    public partial class PortOfLoadingDetails
    {
        public long PortOfLoadingId { get; set; }
        public string PortOfLoadingName { get; set; }
        public string PortOfLoadingDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }
}
