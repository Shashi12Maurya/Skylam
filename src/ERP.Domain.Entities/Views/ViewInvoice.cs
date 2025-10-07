using System;

namespace ERP.Domain.Entities
{
    public partial class ViewInvoice
    {
        //Invoice 
        public long InvoiceID { get; set; }
        public long InvoiceSNo { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public int CompanyId { get; set; }
        public long BranchId { get; set; }
        public int CID { get; set; }
        public long ConsigneeId { get; set; }
        public string ConsigneeAdd { get; set; }

        public string Precarrigeby { get; set; }
        public string PlaceofReceipt { get; set; }
        public string VesselFlightNo { get; set; }
        public string PortofLoading { get; set; }
        public string PortofDischarge { get; set; }
        public string PortofDelivery { get; set; }
        public string AwbbINo { get; set; }
        public string BuyerOrderno { get; set; }
        public string OtherRefrence { get; set; }
        public string BuyerifOther { get; set; }
        public string CountryofOrigin { get; set; }
        public string CountryofDestination { get; set; }
        public string FinalDestination { get; set; }
        public long DeliveryTermId { get; set; }
        public string InvoiceType { get; set; }
        public string ExporterRefrence { get; set; }
        public long PaymentTermId { get; set; }
        public string BLAWB { get; set; }
        public string Transport { get; set; }
        public string PackingRemark { get; set; }
        public int TotalQty { get; set; }
        public double TotalAmount { get; set; }
        public string PackingMarks { get; set; }
        public string ShippingMarks { get; set; }
        public string CartonsDimension { get; set; }
        public int TotalCarton { get; set; }
        public double GrossWeight { get; set; }
        public double NetWeight { get; set; }
        public double TotalVol5 { get; set; }
        public double TotalVol6 { get; set; }
        public double Freight { get; set; }
        public DateTime CustomPIDate { get; set; }
        public string AccountNo { get; set; }
        public string CustomPITerm { get; set; }
        public string CustomPIPayment { get; set; }
        public double InvoiceAmount { get; set; }
        public string AmtWords { get; set; }

        public int UserID { get; set; }

        //Packing Master
        //public long BuyerID { get; set; }
        public string MultiPackingNo { get; set; }
        //public long PackingSerial { get; set; }
        //public DateTime PackingDate { get; set; }
        //public int TotalPackingQty { get; set; }
        //public DateTime EntryDate { get; set; }

        //fobcif
        public int ModeShipmentID { get; set; }
        public string ModeOfShipment { get; set; }

        //buyer
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public int CurrencyID { get; set; }

        //currency
        public string CName { get; set; }
        public string CSName { get; set; }
        public string SessionYear { get; set; }

        public int LutGst { get; set; }
        public double TaxPercentage { get; set; }
        public double ExchangeRate { get; set; }
        public string W_P { get; set; }
        public string OtherRefrenceLUT { get; set; }

        public string ExporterName { get; set; }
        public string ExporterAddress { get; set; }
        public string GSTState { get; set; }
        public string PANNO { get; set; }
        public string GSTPaymentStatusText { get; set; }
        public string DrawbackDeclaration { get; set; }
        public string InputTaxCreditDeclaration { get; set; }
        public string CustomerRiskText { get; set; }
        public string BankChargesText { get; set; }
        public string GoodsDespatchedText { get; set; }
        public string JurisdictionText { get; set; }
        public string ShipmentUndertext { get; set; }
        public string DeclarationText { get; set; }

        public string InvoiceDeliveryTermsName { get; set; }
        public string InvoicePaymentTermsName { get; set; }
        public string NotifyAdd { get; set; }
        public string NotifyAdd2 { get; set; }
    }
}
