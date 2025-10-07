
using System;

namespace ERP.Domain.Entities
{
    public class SizeExcelModel
    {
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public string SizeDesc { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
    }

}
