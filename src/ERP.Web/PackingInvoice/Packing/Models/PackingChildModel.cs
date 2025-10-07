namespace ERP.Web.Areas.Packing.Models
{
    public partial class PackingChildModel
    {
        //IssueChild
        public long PackingChildID { get; set; }
        public long PackingID { get; set; }
        //public long OrderChildID { get; set; }
        public int CartonNo { get; set; }
        public int CartonID { get; set; }
        public int PackingQty { get; set; }
        public int SNo { get; set; }
        public string Barcode { get; set; }
        public long FitemId { get; set; }

        //Ritem 
        public string RitemName { get; set; }
        public string RitemCode { get; set; }

        //orderchild
        public string OrderNo { get; set; }

        //Product
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string Unit { get; set; }
        public int Color { get; set; }
        public string PhotoPath { get; set; }

        //cartondetails
        public string Dimension { get; set; }

        ////Color
        //public string CLName { get; set; }

        public string Size { get; set; }
        public string CLName { get; set; }

        //ShoesCartonChild
        public long ShoesCartonChildId { get; set; }
        public long ShoesCartonMasterId { get; set; }
        public long OrderChildId { get; set; }
        //public long FitemId { get; set; }
        public int SizeId { get; set; }
        //public string Barcode { get; set; }
        public int Qty { get; set; }
        //public int SNo { get; set; }

    }
}
