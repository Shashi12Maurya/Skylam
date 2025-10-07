using System;

namespace ERP.Domain.Entities
{
    public class ProductExcelModel
    {
        public string BuyerName { get; set; }
        public string OrderNo { get; set; }
        public string ProductCategoryName  { get; set; }
        public string ProductSubCategoryName  { get; set; }
        public string StyleName  { get; set; }
        public string ColorName  { get; set; }
        public string UName  { get; set; }
        public DateTime CreatedDate  { get; set; }
        public string ProductCode  { get; set; }
        public string PartyCode  { get; set; }
        public string BarCode  { get; set; }
        public string Name  { get; set; }
        public double Price  { get; set; }
        public double ItemWeight  { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }
        public DateTime EntryDate { get; set; }
        public string SessionYear { get; set; }
        public int UserId { get; set; }
        public string Size { get; set; }
        public string Thickness { set; get; }
        public string Finish { get; set; }
        public string RawMaterial { get; set; }
        public string Brand { get; set; }
        public string ProductStatus { get; set; }
        public double MinLevel { get; set; }
        public double MaxLevel { get; set; }
        public double MRP { get; set; }
    }

}
