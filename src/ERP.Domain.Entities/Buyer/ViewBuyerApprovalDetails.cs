using System;

namespace ERP.Domain.Entities
{
    public partial class ViewBuyerApprovalDetails
    {
        public long BuyerId { get; set; }
        public string BuyerName { get; set; }
        public string BuyerCode { get; set; }
        public string ContactPerson { get; set; }
        public string BuyerAddress { get; set; }
        public string Pincode { get; set; }


        
        public string BuyerPhoneNo { get; set; }
        public string BuyerMobileNo { get; set; }
        public string BuyerFaxNo { get; set; }
        public string BuyerEmail { get; set; }
        public string BuyerWeb { get; set; }
        public string BuyerPANNo { get; set; }
        public string BuyerCSTNo { get; set; }
        public string BuyerUPTTNo { get; set; }
        public string BuyerTINNo { get; set; }
        public string BuyerLocalTAX { get; set; }
        public string BuyerTerms { get; set; }
        public string BuyerDesc { get; set; }
        public long PType { get; set; }
        public int BlackListed { get; set; }

        public string CSName { get; set; }
        public string CName { get; set; }
        public int CID { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string BuyerUserID { get; set; }
        public string BuyerPW { get; set; }
        public int FOB_CIF { get; set; }
        public string LogoPath { get; set; }
        public int IsActive { get; set; }
        public int IsAllowLogin { get; set; }
        public int IsGeneralBuyer { get; set; }
        public int Online_Transfer { get; set; }
        public string BranchCode { get; set; }
        public int IsApproved { get; set; } 
        public int ApprovedBy { get; set; } 
        public DateTime ApprovedDate { get; set; }
        public string BuyerCityName { get; set; }
        public string BuyerCountryName { get; set; }
        public string BuyerStateCode { get; set; }
        public string BuyerStateName { get; set; }
        public int BuyerStateId { get; set; }
        public int BuyerCountryId { get; set; }
        public int BuyerCityId { get; set; }
        public int SalesPersonId { get; set; }
        public string SalesPersonName { get; set; }
        public int BuyerTypeId { get; set; }
        public string BuyerTypeName { get; set; }

    }
}
