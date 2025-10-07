namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductMultipleColorModel
    {
        public long ProductMultipleColorId { get; set; }
        public long FitemId { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; }

        public bool Selected { get; set; }

    }
}
