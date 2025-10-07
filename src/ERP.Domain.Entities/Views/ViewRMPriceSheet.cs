namespace ERP.Domain.Entities
{
    // ViewProduct
    public class ViewRMPriceSheet
    {
        public long RItem_Id { get; set; }
        public string Code { get; set; }
        public string Full_Name { get; set; }
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public long SupplierId { get; set; }
        public long RItemSuppID { get; set; }
        public string SupplierName { get; set; }
        public double Price { get; set; }
        public int SuppUnit { get; set; }
        public string SuppUnitName { get; set; }
        public string SuppUnitSName { get; set; }
        public string Name { get; set; }
        public int PUnit { get; set; }
        public string PUnitName { get; set; }
        public string PUnitSName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

}
