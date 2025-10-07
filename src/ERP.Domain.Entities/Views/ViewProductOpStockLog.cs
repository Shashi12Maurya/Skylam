using System;

namespace ERP.Domain.Entities
{
    public partial class ViewProductOpStockLog
    {

        public long ProductOpStockLogId { get; set; }
        public string BatchNo { get; set; }
        public long FitemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public long RackId { get; set; }
        public string GradeCode { get; set; }
        public string QRCode { get; set; }
        public string DeleteType { get; set; }
        public DateTime QRCodeDeleteDateTime { get; set; }
        public int UserId { get; set; }
        public string ReasonForDelete { get; set; }
        public string UserName { get; set; }
    }
}
