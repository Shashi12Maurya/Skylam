using System;

namespace ERP.Domain.Entities
{
    public partial class ViewAgingList
    {
        public long ProductId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public string GradeCode { get; set; }
        public int FinishId { get; set; }
        public string MFName { get; set; }
        public string ItemCode { get; set; }
        public int NoofDays { get; set; }
        public long CategoryId { get; set; }
        public long SubCategoryId { get; set; }
    }
}
