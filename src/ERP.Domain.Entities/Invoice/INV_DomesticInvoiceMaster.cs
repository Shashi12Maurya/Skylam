using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public partial class INV_DomesticInvoiceMaster
    {
        public long DomesticInvoiceID { get; set; }
        public long DomesticInvoiceSNo { get; set; }
        public string DomesticInvoiceNo { get; set; }
        public DateTime DomesticInvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public long DispatchMasterId { get; set; }
        public string BuyerAddress { get; set; }
        public long BranchId { get; set; }
        public int CID { get; set; }
        public string CSName { get; set; }
        public string MultiPackingNo { get; set; }
        public string BuyerOrderno { get; set; }
        public string PackingMarks { get; set; }
        public string ShippingMarks { get; set; }
        public string CartonsDimension { get; set; }
        public int TotalCarton { get; set; }
        public double GrossWeight { get; set; }
        public double NetWeight { get; set; }
        public double TotalVol5 { get; set; }
        public double TotalVol6 { get; set; }
        public double TotalIGST { get; set; }
        public double TotalCGST { get; set; }
        public double TotalSGST { get; set; }
        public string AmtWords { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public double TotalTaxAmount { get; set; }
        public double TotalAmountAfterTax { get; set; }
        public double Freight { get; set; }
        public double SH { get; set; }
        public double Other { get; set; }
        public double RoundOff { get; set; }
        public double NetAmount { get; set; }
        public string SessionYear { get; set; }
        public int UserID { get; set; }
        public double LessDiscount { get; set; }
        public double AdvanceAmount { get; set; }
        public string Reference { get; set; }

        public string BranchState { get; set; }
        public string BranchAdd { get; set; }
        public string BuyerState { get; set; }
        public long ConsigneeId { get; set; }
        public string ConsigneeAdd { get; set; }
        public string DeliveryNoteDate { get; set; }
        public string RefrenceNoDate { get; set; }
        public string DeliveryTermDiscription { get; set; }
        public string EWayBillNo { get; set; }
        public string OtherRefrenceLUT { get; set; }
        public string FinalDestination { get; set; }
        public string GSTState { get; set; }
        public string PANNO { get; set; }
        public string DispatchDocNo { get; set; }
        public string DispatchThrough { get; set; }
        public string DeclarationText { get; set; }
        public string TaxAmtWords { get; set; }
        public long DeliveryTermId { get; set; }
        public long PaymentTermId { get; set; }
        public string MotorVehicleNo { get; set; }
        public string BillOfLading { get; set; }
        public int UserInvoiceNo { get; set; }

        public long DispatchBranchId { get; set; }
        public int IsDispatchBranchId { get; set; }
        public string BuyerGSTIN { get; set; }
        public string DispatchBranchName { get; set; }
        public string DispatchBranchState { get; set; }
        public string DispatchBranchAddress { get; set; }
        public string DispatchBranchGSTIN { get; set; }
        public double NetBalance { get; set; }
        public double PreviousBalance { get; set; }
        public virtual ICollection<INV_DomesticInvoiceChild> INV_DomesticInvoiceChild { get; set; }
        public virtual ICollection<INV_DispatchInvoice> INV_DispatchInvoice { get; set; }
        public double BuyerInvoiceAmount { get; set; }
        public double TCSDeductAmount { get; set; }
        public int IsScrapInvoice { get; set; }
        public int EInvoiceStatus { get; set; }
        
    }
}
