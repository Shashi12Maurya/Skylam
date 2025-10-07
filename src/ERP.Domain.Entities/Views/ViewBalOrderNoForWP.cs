namespace ERP.Domain.Entities
{
    public class ViewBalOrderNoForWP
    {
        public long OrderMasterID { get; set; }
        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public int BalanceQtyForWorkPlan { get; set; }
    }
}
