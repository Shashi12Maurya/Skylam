using System;

namespace ERP.Domain.Entities
{
	public class AccountingDetail
	{
		public string LedgerName { get; set; }
		public string LedgerGroup { get; set; }
		public double Amount { get; set; }
	}
}
