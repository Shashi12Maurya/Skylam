using System;

namespace ERP.Domain.Entities
{
    public class ArticleMovementDto
    {
        public string MovementType { get; set; }       // "Fast Moving" or "Slow Moving"
        public string ItemCode { get; set; }           // Product Code from ProductDetails
        public int TotalQtySold { get; set; }         // Use long (Int64) for large quantities
        public int TotalOrders { get; set; }           // Number of distinct orders
        public DateTime? LastSoldDate { get; set; }    // Most recent sale date (nullable)
    }
}
