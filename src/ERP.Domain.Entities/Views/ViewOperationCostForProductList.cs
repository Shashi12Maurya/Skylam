using System;
namespace ERP.Domain.Entities
{
    public partial class ViewOperationCostForProductList
    {
        //public long OperationCostID { get; set; }
        public long ProductID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double LabourCharge { get; set; }
        public DateTime EntryDate { get; set; }
        public long MasterBelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public long BelongTo { get; set; }
        public string ProductSubCategoryName { get; set; }
    }
}
