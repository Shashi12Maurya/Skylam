using System;

namespace ERP.Domain.Entities
{
    public partial class DelLog_ProductDetails
    {
        public long ProductLogId { get; set; } 
        public long ProductId { get; set; }     
        public string Name { get; set; }        
        public string Code { get; set; }      
        public DateTime ProductDeleteDateTime { get; set; }
        public int UserId { get; set; }        
    }
}
