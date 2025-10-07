namespace ERP.Domain.Entities
{
    public partial class ViewOrderNoWithBuyer
    {
        public long OrderMasterID { get; set; }
        public string OrderNoWithBuyer { get; set; }
        public string BuyerCode { get; set; }
        public string OrderNo { get; set; }
    }
}
