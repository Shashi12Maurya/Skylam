using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Domain.Entities
{
    public class ProductOpStockExcelModel
                 
    {
        public long ProductOpStockId { get; set; }
        public long ProductId { get; set; }
        public long RackId { get; set; }
        public string QRCode { get; set; }
        public DateTime ProductOpStockEntryDate { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int Verify { get; set; }
        public int Quantity { get; set; }
        public string BatchNo { get; set; }

        // new fields on 03/Aug
        public string GradeCode { get; set; }
        public string PRDQR { get; set; }
        public string Presss { get; set; }
        public string LoadId { get; set; }
        public int Dlite { get; set; }
        public int SNo { get; set; }
        public string Reason { get; set; }
        public int QRDispatchStatus { get; set; }


        //public long FitemId { get; set; }
        public string Code { get; set; }
        //public double Qty { get; set; }
        //public string ColorName { get; set; }
        //public string SizeName { get; set; }
        //public double Rate { get; set; }
        //public double Amount { get; set; }
        //public string SessionYear { get; set; }
        //public int UserID { get; set; }
        //public DateTime OpeningStockEntryDate { get; set; }

    }
}
