namespace ERP.Domain.Entities
{
    public partial class ViewProductWithoutPhoto
    {
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int Color { get; set; }
        public string Size { get; set; }
        public int SizeId { get; set; }
        public string PhotoPath { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductSubCategoryID { get; set; }
        public long ProductCategoryID { get; set; }
        public string ProductCategoryName { get; set; }
        public string PartyCode { get; set; }
        public long RitemId { get; set; }

    }
}
