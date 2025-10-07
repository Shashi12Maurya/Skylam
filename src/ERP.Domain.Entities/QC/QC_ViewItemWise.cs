using System;

namespace ERP.Domain.Entities
{
    public partial class QC_ViewItemWise
    {
        public long QCVerifyId { get; set; }
        public long QCId { get; set; }
        public int QCCompleteStatus { get; set; }
        public DateTime QCCompleteDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string GradeCode { get; set; }
        public int Quantity { get; set; }       
        public string Code { get; set; }
        public string Name { get; set; }       
        public int ThicknessId { get; set; }
        public int FinishId { get; set; }
        public string THName { get; set; }
        public string MFName { get; set; }
        public string Remarks { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string OrderNo { get; set; }
        public string BuyerName { get; set; }
        public long BuyerId { get; set; }
        public long OrderMasterId { get; set; }
        public long FitemId { get; set; }
        public string MasterCode { get; set; }
    }
}
