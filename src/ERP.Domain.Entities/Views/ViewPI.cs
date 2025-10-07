using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPI
    {
        public long PIMasterId { get; set; }
        public long PIChildId { get; set; }
        public long PISNo { get; set; }
        public string PINo { get; set; }
        public DateTime PIDate { get; set; }
        public long BuyerID { get; set; }
        public long ConsigneeId { get; set; }
        public string ConsigneeAdd { get; set; }
        public long CID { get; set; }
        public long OrderId { get; set; }
        // public int CompanyId { get; set; }
        // public long BranchId { get; set; }
        public string Notify { get; set; }
        public string Precarrigeby { get; set; }
        public string PlaceofReceipt { get; set; }
        // public string VesselFlightNo { get; set; }
        public string PortofLoading { get; set; }
        public string PortofDischarge { get; set; }
        public string PortofDelivery { get; set; }
        public string AwbbINo { get; set; }
        public string BuyerOrderno { get; set; }
        public string Name { get; set; }
        public string PhotoPath { get; set; }
        public string CountryofOrigin { get; set; }
        public string CountryofDestination { get; set; }
        public string FinalDestination { get; set; }
        // public string Terms { get; set; }
        // public string ExporterRefrence { get; set; }
        public string PayemntTerm { get; set; }
        //  public string BLAWB { get; set; }
        // public DateTime CustomPIDate { get; set; }
        //  public string AccountNo { get; set; }
        //   public string CustomPITerm { get; set; }
        //   public string CustomPIPayment { get; set; }
        //   public string Transport { get; set; }
        //  public string PIRemark { get; set; }
        public int Qty { get; set; }
        public double Amount { get; set; }
        public double Price { get; set; }
        public string ProductSizeName { get; set; }
        //public string SessionYear { get; set; }
        //public int UserID { get; set; }

        //buyer
        public string BuyerCode { get; set; }
        //  public int CurrencyID { get; set; }

        //consignee
        //  public string ConsigneeCode { get; set; }
        public string ConsigneeName { get; set; }

        //fobcif
        public int ModeShipmentID { get; set; }
        public string ModeOfShipment { get; set; }

        //order
        public string OrderNo { get; set; }

        //currencyF
        public string CLName { get; set; }
        public string CSName { get; set; }

        public string Code { get; set; }
        public string Unit { get; set; }
    }
}
