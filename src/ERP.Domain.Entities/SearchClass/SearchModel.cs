using System;

namespace ERP.Domain.Entities
{
    public partial class SearchDetails
    {
        public long[] IssueRMChangeID { get; set; }
        public long[] PRMasterId { get; set; }
    }
    public class SearchModel
    {
        public string searchvalue { get; set; }
        public double RequiredQty { get; set; }
        public double ReserveQty { get; set; }
        public double StockQty { get; set; }
        public long RitemId { get; set; }
        public long OrderId { get; set; }
        public long belongto { get; set; }
        public long[] fitemids { get; set; }
        public int DieId { get; set; }
        public long FitemId { get; set; }
        public int SizeId { get; set; }
        public string ProcessName { get; set; }
        public long PlanChildId { get; set; }
        public int ComponentId { get; set; }
        public int ProcessId { get; set; }

    }

    public class RMProSearch
    {
        public int RMPropertiesID { get; set; }
        public string RMPropertiesName { get; set; }
        public string RMPropertiesRemark { get; set; }
        public int RMPropertiesIsPrintOnPo { get; set; }
        public int RMPropertiesIsMaster { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }

        public int RMPropertiesValId { get; set; }
        public string RMPropertiesValue { get; set; }
        public long CategoryID { get; set; }
    }
    public class BuyerInstructionSearch
    {
        public string Instruction { get; set; }
        public long BuyerId { set; get; }
        public long StatusId { set; get; }
    }
    public class CopyCostingModel
    {
        public long FitemId { get; set; }
        public long SizeId { get; set; }
        public long[] MultipleProductId { get; set; }
    }
    public class CopyProductModel
    {
        public long SourceFitemId { get; set; }
        public long BuyerId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
