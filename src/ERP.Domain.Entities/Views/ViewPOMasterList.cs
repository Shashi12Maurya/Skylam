using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ViewPOMasterList
    {
        public long POID { get; set; }
        public string PONO { get; set; }
        public DateTime PODate { get; set; }
        public DateTime DLDate { get; set; }
        public double Amount { get; set; }
        public long BranchId { get; set; }
        public long SID { get; set; }
        public string SupplierName { get; set; }
        public string BranchName { get; set; }
        public string CurrencyName { get; set; }
        public short CancelStatus { get; set; }
        public int IsApproved { get; set; }
        public int CID { get; set; }
        public int POTypeId { get; set; }
        public string POTypeName { get; set; }
        public string Sessionyear { get; set; }
        public long Buyerid { get; set; }
        public string BuyerName { get; set; }
        public string BranchCode { get; set; }
        public DateTime EntryDate { get; set; }
        public double NetAmount { get; set; }
        public long ShipToId { get; set; }
        public string ShipToAddress { get; set; }
        public string ShipTo { get; set; }
        public string UserName { get; set; }
        public DateTime ApprovedDate { get; set; }
        public long ApprovedBy { get; set; }
        public string ApprovalName { get; set; }
    }
}
