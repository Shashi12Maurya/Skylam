using System;

namespace ERP.Web.Areas.GRN.Models
{
    public partial class GRNFileModel
    {
        public long GRNFileId { get; set; }
        public long GRNId { get; set; }
        public string FileLocation { get; set; }
        public string FileName { get; set; }
        public DateTime UploadDate { get; set; }
        public int IsPhoto { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public string DocumentTypeName { get; set; }
    }
}