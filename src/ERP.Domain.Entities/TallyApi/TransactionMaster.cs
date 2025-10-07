using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
	public class TransactionMaster
	{
		public string DocumentType { get; set; }
		public string DocumentNo { get; set; }
		public string DocumentDate { get; set; } 
		public string Reference_No { get; set; }
		public string Reference_Date { get; set; }
		public string InstumentNo { get; set; }
		public string InstumentDate { get; set; }
		public string Narration { get; set; }
		public List<LedgerDetail> LedgerDetails { get; set; }
	}
}
