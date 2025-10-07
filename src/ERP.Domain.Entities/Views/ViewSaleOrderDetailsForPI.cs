namespace ERP.Domain.Entities
{
    public class ViewSaleOrderDetailsForPI
    {
        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int Qty { get; set; }
        public int Size { get; set; }               //sizeid
        public string ProductSizeName { get; set; }
        public double Price { get; set; }
        public string CLName { get; set; }
        public string PhotoPath { get; set; }
        public string PartyCode { get; set; }
        public string Unit { get; set; }
        public string CSName { get; set; }
        public int WPQty { get; set; }
        public string WPRemark { get; set; }

    }
}
