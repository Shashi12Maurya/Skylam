using System;

namespace ERP.Domain.Entities
{
    public partial class ViewRequisitionDetails
    {
        public int SNo { get; set; }
        public string PlanNo { get; set; }
        public string RequisitionNo { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string RMCode { get; set; }
        public string Full_Name { get; set; }
        public string CostUnitSName { get; set; }
        public string Title { get; set; }
        public double IssueQty { get; set; }
        public double RequiredQty { get; set; }
        public double ReserveQty { get; set; }
        public double BalanceQty { get; set; }
        public double RMStock { get; set; }

        public string OrderNo { get; set; }
        public string BuyerCode { get; set; }
        public long PlanId { get; set; }
        public DateTime RequisitionDate { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }

    }
}
