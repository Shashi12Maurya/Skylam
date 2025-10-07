using System;

namespace ERP.Domain.Entities
{
    public partial class ViewInvoiceList
    {
        //Invoice 
        public long InvoiceID { get; set; }
        public long InvoiceSNo { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public int CID { get; set; }

        public string MultiPackingNo { get; set; }

        public int ModeShipmentID { get; set; }
        public string ModeOfShipment { get; set; }

        public string BuyerCode { get; set; }
        public int CurrencyID { get; set; }


        public string CSName { get; set; }
        public string SessionYear { get; set; }


    }
}
