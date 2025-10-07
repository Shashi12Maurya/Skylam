using System;

namespace ERP.Domain.Entities
{
    public partial class TblProductionScrapUses
    {
        public long ScrapUsesId { get; set; }
        public long PlanId { get; set; }
        public long PRMasterId { get; set; }
        public long RitemId { get; set; }
        public DateTime ScrapUsesDate { get; set; }
        public double ScrapIssue { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public long PressMasterId { set; get; }
    }
}
