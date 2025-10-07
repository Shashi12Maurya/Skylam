using System;

namespace ERP.Web.Areas.Packing.Models
{
    public partial class OrderItemsForPackingModel
    {
        public long OrderMasterID { get; set; }
        public long OrderChildID { get; set; }
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }

        public long MainProductId { get; set; }
        public long ProductSubCategoryID { get; set; }
        public string ProductSubCategoryName { get; set; }
        public long ProductCategoryID { get; set; }
        public int Qty { get; set; }
        public int Size { get; set; }

        public double Price { get; set; }
        public double Amount { get; set; }
        public string CLName { get; set; }
        public string Strap { get; set; }
        public string Unit { get; set; }
        public string ProductFabric { get; set; }
        public string ProductQuilting { get; set; }

        public string Embroidery { get; set; }
        public string ProductSizeName { get; set; }

        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }

        public int BalanceQty { get; set; }
        public int ReceiveQty { get; set; }
        public int PackingQty { get; set; }

        public string PhotoPath { get; set; }

        //Ritem
        public string LeatherName { get; set; }
    }
}
