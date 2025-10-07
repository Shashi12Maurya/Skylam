using System;

namespace ERP.Domain.Entities
{
    public class RawMaterialExcelModel
    {
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string RawMaterialCode { get; set; }
        public string Name { get; set; }
        public string ColorName { get; set; }
        public string SizeName { get; set; }
        public string HSNCode { get; set; }
        public string SuppUnit { get; set; }
        public string FactoryUnit { get; set; }
        public double ConversionFactor { get; set; }
        public double MinimumLevel { get; set; }
        public double MaximumLevel { get; set; }
        public double CostingWast { get; set; }
        public double BOMWast { get; set; }
        public double MaximumWastage { get; set; }
        public double PCSWeight { get; set; }
        public string RMDescription { get; set; }
        public string SupplierDescription { get; set; }
        public string Title { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public int RMUpdateUser { get; set; }
        public string RItemSupp { get; set; }
        public string GSM { get; set; }

    }

}
