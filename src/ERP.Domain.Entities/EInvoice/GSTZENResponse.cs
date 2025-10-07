using System;

namespace ERP.Domain.Entities
{
    public class GSTZENResponse
    {
        public long invoiceid { get; set; }
        //public int status { get; set; }
        public string message { get; set; }
        public string Irn { get; set; }
        public DateTime? AckDt { get; set; }
        public string AckNo { get; set; }
        public DateTime? EwbDt { get; set; }
        public string EwbNo { get; set; }
        //public string Status { get; set; }
        public string Remarks { get; set; }
        public string AckNoStr { get; set; }
        //public string InfoDtls { get; set; }
        public DateTime? EwbValidTill { get; set; }
        public string SignedQRCode { get; set; }
        public string SignedInvoice { get; set; }
        public string uuid { get; set; }
        public string SignedQrCodeImgUrl { get; set; }
        public string InvoicePdfUrl { get; set; }
        public string IrnStatus { get; set; }
        public string EwbStatus { get; set; }
        public string Irp { get; set; }
    }
}
