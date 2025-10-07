namespace ERP.Web.Areas.RM.Models
{
    public partial class QuickTestModel
    {
        public int ID { get; set; }
        public string TestName { get; set; }
        public int MasterBelongTo { get; set; }
        public bool Selected { get; set; }
    }
}
