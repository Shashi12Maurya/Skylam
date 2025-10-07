using System;

namespace ERP.Domain.Entities
{
    public class SubCategoryExcelModel
    {
        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }
        public string Description { get; set; }
        public long CategoryID { get; set; }
        public int HSNId { get; set; }
        public string HSNCode { get; set; }
        public string CategoryName { get; set; }
    }

}
