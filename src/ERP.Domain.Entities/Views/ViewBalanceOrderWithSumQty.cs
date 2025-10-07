using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBalanceOrderWithSumQty
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public string BuyerName { get; set; }
        public int OrderQty { get; set; }
        public string DispatchNo { get; set; }
        public int DispatchCompleteStatus { get; set; }
        //public string GradeCode { get; set; }
        public long BuyerId { get; set; }
        public int IsApproved { get; set; }
        public DateTime OrderDate { get; set; }
        public long OrderSheetCloseId { get; set; }
        public DateTime CloseDate { get; set; }
        public string CloseRemark { get; set; }
        public int SalesPersonId { get; set; }
        public string EmployeeName { get; set; }
        //public long FitemId { get; set; }
        public int BrandId { get; set; }
        public long MasterBelongTo { get; set; }
        public string BrandName { get; set; }
        public string ProductCategoryName { get; set; }
        public double OrderAmount { get; set; }
    }
}
