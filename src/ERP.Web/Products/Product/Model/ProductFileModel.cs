using System;

namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductFileModel
    {
        public long ProductFileId { get; set; }
        public long FitemId { get; set; }
        public string FileLocation { get; set; }
        public string FileName { get; set; }

        public DateTime UploadDate { get; set; }
        public int IsPhoto { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public string DocumentTypeName { get; set; }
    }
}