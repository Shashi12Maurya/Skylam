using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class RackExcelModel
    {
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public string StateCode { get; set; }
        public long RackSNo { get; set; }
        public string LineNo { get; set; }
        public DateTime? EntryDate { get; set; }
        public string LineCode { get; set; }
        public long LineSNo { get; set; }
        public long StoreId { get; set; }
        public int? UserId { get; set; }
        public string SessionYear { get; set; }
        public string StoreName { get; set; }
        public string Remark { get; set; }
    }
}
