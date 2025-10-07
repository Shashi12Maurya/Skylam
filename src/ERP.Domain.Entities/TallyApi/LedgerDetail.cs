using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
	public class LedgerDetail
	{
		public string LedgerName { get; set; }
		public decimal DrAmount { get; set; }
		public decimal CrAmount { get; set; }
		public List<BillDetail> BillList { get; set; } 
	}
}
