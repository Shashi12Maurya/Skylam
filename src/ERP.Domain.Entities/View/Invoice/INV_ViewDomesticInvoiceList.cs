using System;

namespace ERP.Domain.Entities
{
    public partial class INV_ViewDomesticInvoiceList
    {
        //Invoice 
        public long DomesticInvoiceID { get; set; }
        public long DomesticInvoiceSNo { get; set; }
        public string DomesticInvoiceNo { get; set; }
        public DateTime DomesticInvoiceDate { get; set; }
        public long BuyerID { get; set; }
        public int CID { get; set; }
        public string MultiPackingNo { get; set; }

        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerOrderno { get; set; }
        public long BranchID { get; set; }


        public string BranchName { get; set; }
        public string SessionYear { get; set; }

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
        public long DeliveryTermId { get; set; }
        public long PaymentTermId { get; set; }
        public string MotorVehicleNo { get; set; }
        public string BillOfLading { get; set; }
        public int UserInvoiceNo { get; set; }
        public long DispatchMasterId { get; set; }
        public string DispatchNo { get; set; }
        public string Irn { get; set; }
        public DateTime ApprovedDate { get; set; }
        public int ApprovedBy { get; set; }
        public int IsApproved { get; set; }
        public long DomesticInvoiceApprovalId { get; set; }
        public string DomesticApprovedBy { get; set; }
    }
}
