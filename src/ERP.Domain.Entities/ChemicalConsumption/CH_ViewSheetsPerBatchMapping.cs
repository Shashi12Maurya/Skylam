using System;

namespace ERP.Domain.Entities
{
    public partial class CH_ViewSheetsPerBatchMapping
    {
        public long BatchMappingId { get; set; }
        public int CompositionTypeId { get; set; }
        public int GSMId { get; set; }
        public long NoOfSheets { get; set; }
        public string Remarks { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public string CompositionType { get; set; }
        public string GSMName { get; set; }
        public double BatchCapacity { get; set; }
        public double ChemPerSheet { get; set; }
    }
}
