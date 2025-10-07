using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
	public class PaymentTransactionRequest
	{
		public List<TransactionMaster> Transactions { get; set; }
	}
}
