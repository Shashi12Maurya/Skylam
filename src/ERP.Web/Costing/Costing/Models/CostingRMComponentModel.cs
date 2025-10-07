using Microsoft.AspNetCore.Mvc.Rendering;

namespace ERP.Web.Areas.Costing.Models
{
    public partial class CostingRMComponentModel
    {
        public long CostingRMComponentID { get; set; }
        public long CostingID { get; set; }
        //public long CostingRMID { get; set; }
        public long RitemId { get; set; }
        public long CompID { get; set; }
        public double Length { get; set; }
        public double Breadth { get; set; }
        public double Height { get; set; }
        public int CompQty { get; set; }
        public double Area { get; set; }
        public int SerialNo { get; set; }
        public int CompGroupId { get; set; }
        public string Remark { get; set; }
        public string Photo { get; set; }

        public string CompName { get; set; }
        public string CompGroupName { get; set; }

        public int IsComponent { get; set; }
        public double RMQty { get; set; }
        public double RMPrice { get; set; }  //rate
        public double CWAS { get; set; }
        public double BOMWAS { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }

        public string RMCategory { get; set; }
        public string RMSubCategory { set; get; }
        public string Name { set; get; }
        public string RMCode { set; get; }
        public string CostUnitSName { get; set; }

        //public SelectList RMCategoryList { set; get; }
        //public SelectList RMSubCategoryList { set; get; }
        //public SelectList RMList { set; get; }
        public SelectList SupplierList { set; get; }
        public SelectList CompGroupList { get; set; }
        public SelectList ComponentList { get; set; }

        public SelectList ProcessList { set; get; }
        public int ProcessID { get; set; }
        public string ProcessName { set; get; }

        public long RMComboChildID { get; set; }
        public long RMComboID { get; set; }
        public double Amount { get; set; }
        public SelectList RMSubCategoryList { get; set; }
        public SelectList RMList { get; set; }
   public long CategoryID { get; set; }
        public long SubCategoryID { get; set; }
    }
}
