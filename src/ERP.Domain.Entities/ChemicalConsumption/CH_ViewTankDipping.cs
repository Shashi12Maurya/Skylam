using System;

namespace ERP.Domain.Entities
{
    public partial class CH_ViewTankDipping
    {
        public long TankDippingId { get; set; } 
        public DateTime TankDippingDate { get; set; }
        public int CompositionTypeId { get; set; }  
        public double Opening { get; set; }  
        public int UserID { get; set; }  
        public string SessionYear { get; set; }  
        public DateTime EntryDate { get; set; }
        public string CompositionType { get; set; }
    }
}
