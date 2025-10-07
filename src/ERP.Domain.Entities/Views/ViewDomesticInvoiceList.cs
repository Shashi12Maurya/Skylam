using System;

namespace ERP.Domain.Entities
{
    public partial class ViewDomesticInvoiceList
    {
        //Invoice 
        public long DomesticInvoiceID { get; set; }
        public long DomesticInvoiceSNo { get; set; }
        public string DomesticInvoiceNo { get; set; }
        public DateTime DomesticInvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public int CID { get; set; }
        public string MultiPackingNo { get; set; }

        public string BuyerCode { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerOrderno { get; set; }
        public long BranchID { get; set; }


        public string BranchName { get; set; }
        public string SessionYear { get; set; }


    }
}
