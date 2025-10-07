using System;

namespace ERP.Domain.Entities
{
    public partial class ViewPartPrint
    {
        public long PartID { get; set; }
        public int CompId { get; set; }
        public string Comp_Name { get; set; }
        public string ShortCode { get; set; }
        public string DWGNo { get; set; }
        public string PartCode { get; set; }
        public string MAT { get; set; }
        public double Weight { get; set; }
        public string Recovery { get; set; }
        public string SheetThikness { get; set; }
        public string SurfaceTreatment { get; set; }
        public int Qty { get; set; }
        public string Remark { get; set; }
        public DateTime EntryDate { get; set; }
        public long FitemId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string HSNCode { get; set; }
        public long RitemId { get; set; }
        public string RMName { get; set; }
        public string RMCode { get; set; }
        public string CName { get; set; }
        public string AddressOffice { get; set; }
        public string AddressWork { get; set; }
        public int ComponentTypeID { get; set; }
        public string ComponentTypeName { get; set; }
        public long MasterBelongTo { get; set; }
        public string ProductCategoryName { get; set; }
        public string ProductSubCategoryName { get; set; }
        public string CodeAlias { get; set; }
        public string PartyCode { get; set; }
        public string Barcode { get; set; }
        public double Minlevel { get; set; }
        public double MRP { get; set; }
        public string UName { get; set; }
        public string USName { get; set; }
        public double ItemWeight { get; set; }
    }
}
