using System;

namespace ERP.Domain.Entities
{
    public class ViewBalanceOrderForDispatchReport
    {
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public int Qty { get; set; }
        public int Size { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public string CLName { get; set; }
        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        public string ProductSizeName { get; set; }
        public string Unit { get; set; }
        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        public int CancelStatus { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public string PhotoPath { get; set; }
        public string OrderChildRemark { get; set; }
        public int IsShoesOrder { get; set; }
        public DateTime MyDeliveryDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int BalanceQtyForPacking { get; set; }

        public string SizeBarcode { get; set; }
        public string SizePartyCode { get; set; }
        public double SizeMRP { get; set; }
        public string SizeDiscription { get; set; }
        public int DelayDays { get; set; }

    }
}
