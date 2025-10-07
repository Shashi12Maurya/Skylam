using System;

namespace ERP.Domain.Entities
{
    public class ViewBalanceOrderForWP
    {
        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public int Qty { get; set; }
        public int Size { get; set; }               //sizeid
        public string ProductSizeName { get; set; }
        public string CLName { get; set; }
        public string Unit { get; set; }

        public string OrderNo { get; set; }
        public long BuyerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }

        public int CancelStatus { get; set; }

        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }

        public int BalanceQtyForWorkPlan { get; set; }

        public string PhotoPath { get; set; }
        public int CurrencyID { get; set; }

        public int SNo { get; set; }

        public int IsShoesOrder { get; set; }
        public int MatReviewStatus { get; set; }

    }
}
