using System;

namespace ERP.Domain.Entities
{
    public partial class RMGroupDetails
    {
        public int RMGroupId { get; set; }
        public string RMGroupName { get; set; }
        public string RMGroupDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public int InventryValuation { get; set; }
    }
}
