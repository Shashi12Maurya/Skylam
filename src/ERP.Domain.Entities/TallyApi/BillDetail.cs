using System;

namespace ERP.Domain.Entities
{
	public class BillDetail
	{
		public string BillName { get; set; }
		public decimal BillDrAmt { get; set; }
		public decimal BillCrAmt { get; set; }
	}
}
