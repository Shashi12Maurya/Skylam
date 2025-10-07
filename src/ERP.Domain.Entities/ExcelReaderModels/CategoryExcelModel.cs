
using System;

namespace ERP.Domain.Entities
{
    public class CategoryExcelModel
    {
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ShortCode { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

}
