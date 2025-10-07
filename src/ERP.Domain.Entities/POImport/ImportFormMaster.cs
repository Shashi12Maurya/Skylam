using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class ImportFormMaster
    {
        public long ImportFormMasterID { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int CurrencyId { get; set; }
        public double Conversion { get; set; }
        public string BillOfEntryNo { get; set; }
        public DateTime BillOfEntryDate { get; set; }
        public double TotalFreight { get; set; }
        public double TotalInsurance { get; set; }
        public double TotalQty { get; set; }
        public double TotalAmountRs { get; set; }
        public double ClearingCharges { get; set; }
        public DateTime EntryDate { get; set; }
        public int UserId { get; set; }
        public string SessionYear { get; set; }
        public long BranchId { get; set; }
        public long SupplierId { get; set; }
        public int FooterCurrencyId { get; set; }
        public double FooterConversion { set; get; }
        public double FooterAmount { set; get; }
        public virtual ICollection<ImportFormChild> ImportFormChild { get; set; }
    }
}
