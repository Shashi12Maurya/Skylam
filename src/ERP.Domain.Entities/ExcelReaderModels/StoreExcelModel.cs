using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class StoreExcelModel
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public string StateCode { get; set; }
        public int BranchId { get; set; }
        public DateTime? EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int? UserId { get; set; }
    }
}
