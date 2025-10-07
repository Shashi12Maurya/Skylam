using System;

namespace ERP.Domain.Entities
{
    public partial class ViewScrapUsesList
    {
        public long ScrapUsesId { get; set; }
        public long PlanId { get; set; }
        public long PRMasterId { get; set; }
        public long RitemId { get; set; }
        public double ScrapIssue { get; set; }
        public string PlanNo { get; set; }
        public string PRRecvNo { get; set; }
        public string Code { get; set; }
        public string Full_Name { get; set; }
        public string Title { get; set; }
        public string Unit { get; set; }
        public DateTime ScrapUsesDate { get; set; }
    }
}
