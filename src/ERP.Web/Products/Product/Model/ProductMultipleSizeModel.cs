namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductMultipleSizeModel
    {
        public long ProductMultipleSizeId { get; set; }
        public long FitemId { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public double SizePrice { get; set; }

        public string SizeBarcode { get; set; }
        public string SizePartyCode { get; set; }
        public bool Selected { get; set; }

        public double SizeMRP { get; set; }
        public string SizeDiscription { get; set; }
    }
}
