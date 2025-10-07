using System;

namespace ERP.Domain.Entities
{
	public class InventoryDetail
	{
		public string ItemSalesAllocation { get; set; }
		public string ItemName { get; set; }
		public string ItemCode { get; set; }
		public string ItemGroup { get; set; }
		public string ItemUOM { get; set; }
		public string ItemHSN { get; set; }
		public string GSTRate { get; set; }
        public string GodownName { get; set; }
		public string BatchName { get; set; }
		public int Qty { get; set; }
		public double Rate { get; set; }
		public double Discount { get; set; }
		public double Amount { get; set; }

	}
}
