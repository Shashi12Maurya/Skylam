using System.Collections.Generic;

namespace ERP.Domain.Entities
{
	public class TransactionModel
	{
		public string DocumentType { get; set; }
		public string DocumentNo { get; set; }
		public string DocumentDate { get; set; }
		public string Reference_Orginal_No { get; set; }
		public string Reference_Orginal_Date { get; set; }
		public string PartyName { get; set; }
		public string PartyCode { get; set; }
		public string Addressline1 { get; set; }
		public string Addressline2 { get; set; }
		public string Addressline3 { get; set; }
		public string Addressline4 { get; set; }
		public string Addressline5 { get; set; }
		public string Country { get; set; }
		public string State { get; set; }
		public string PlaceofSupply { get; set; }
		public string PinCode { get; set; }
		public string GSTIN { get; set; }
		public string Narration { get; set; }
		public double InvoiceAmt { get; set; }
		public List<InventoryDetail> InventoryDetails { get; set; }
		public List<AccountingDetail> AccountingDetails { get; set; }
		
	}
}
