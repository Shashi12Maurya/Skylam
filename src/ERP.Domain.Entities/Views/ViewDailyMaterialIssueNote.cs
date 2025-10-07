using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDailyMaterialIssueNote
    {
        public string RecordName { get; set; }
        public int RecordType { get; set; }
        public long RecordMasterId { get; set; }
        public long RecordChildId { get; set; }
        public DateTime RecordDate { get; set; }
        public long RefrenceId { get; set; }
        public string RefrenceNo { get; set; }
        public long RitemId { get; set; }
        public string Code { get; set; }
        public string Full_Name { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
        public long RackId { get; set; }
        public string RackNo { get; set; }
        public string LotNo { get; set; }
        public string Title { get; set; }
        public double IssueQty { get; set; }
        public string Unit { get; set; }
        public double Rate { get; set; }
        public double Amount { get; set; }
        public long CategoryID { get; set; }
        public string CategoryName { get; set; }

        public long SubCategoryID { get; set; }
        public string SubCategoryName { get; set; }

    }
}
