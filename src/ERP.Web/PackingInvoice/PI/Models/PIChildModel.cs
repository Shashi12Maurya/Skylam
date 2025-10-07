
namespace ERP.Web.Areas.PI.Models
{
    public partial class PIChildModel
    {
        //PIChild
        public long PIChildId { get; set; }
        public long PIMasterId { get; set; }
        public long FitemID { get; set; }
        public int Qty { get; set; }
        public double Price { get; set; }
        public double Amount { get; set; }
        public int SNo { get; set; }

        //product
        public string Code { get; set; }
        public string Name { get; set; }
        public string PartyCode { get; set; }
        public string Description { get; set; }

        //color
        public string CLName { get; set; }

        public string QtyUnit { get; set; }
        public string Unit { get; set; }

        public long OrderChildID { get; set; }
        public int SizeId { get; set; }
        public string ProductSizeName { get; set; }

    }
}
