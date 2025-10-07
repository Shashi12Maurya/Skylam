using System;

namespace ERP.Domain.Entities
{
    public partial class ProductBrandChange
    {
        public long ProductBrandChangeId { get; set; } 
        public long FromProductId {get; set;}
        public long ToProductId {get; set; }
        public int NumberOfSheet {get; set;}        
        public DateTime EntryDate { get; set;}       
        public string SessionYear { get; set; }       
        public int UserId { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
        public int IsQRScan { get; set; }

    }
}
