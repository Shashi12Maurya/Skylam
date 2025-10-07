using System;

namespace ERP.Web.Areas.Product.Models
{
    public partial class ProductProcessPicturesModel
    {
        public long ProductProcessPicturesId { get; set; }
        public long FitemId { get; set; }
        public int ProcessId { get; set; }
        public string FileLocation { get; set; }
        public string FileName { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }

        public string ProcessName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
}