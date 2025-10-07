using System;

namespace ERP.Domain.Entities
{
    public partial class DepotSetUp
    {
        public long DepotSetUpID { get; set; } 
        public long BuyerId { get; set; } 
        public string UrlBaseName { get; set; } 
        public string DBName { get; set; } 
    }
}
