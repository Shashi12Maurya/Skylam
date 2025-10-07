using System;

namespace ERP.Domain.Entities
{
    public class ViewRItemShow
    {
        public long CategoryID { get; set; } // RItem_Id
        public string CategoryName { get; set; } // Name (length: 50)
        public long SubCategoryID { get; set; } // RItem_Id
        public string SubCategoryName { get; set; } // Name (length: 50)
        public long RitemId { get; set; } // RItem_Id
        public string Name { get; set; } // Name (length: 50)
        public string Code { get; set; } // Code (length: 50)
        public string Title { get; set; } // Title
        public int CostUnit { get; set; } // cost unit 
        public string CostUnitName { get; set; } // cost unit
        public string CostUnitSName { get; set; } // cost unit
        public int MasterBelongTo { get; set; } // MasterBelongTo
        public string Finish { get; set; } // Finish (length: 50)
        public string Thickness { get; set; } // Thickness (length: 50)
        public string Colour { get; set; } // Colour (length: 50)
        public string SizeName { get; set; } // SizeName (length: 50)
        public int PUnit { get; set; } // PUnit (length: 50)
        public string PUnitName { get; set; } // cost unit
        public string PUnitSName { get; set; } // cost unit
        public double CostPrice { get; set; } // CostPrice
        public double ConversionFactor { get; set; } // ConversionFactor
        public int UserId { get; set; } // UserID
        public string ColorFast { get; set; } // ColorFast (length: 6)
        public string Description { get; set; } // Description
        public string Full_Name { get; set; } // Full_Name
        public string SuppCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public int RMBrandId { get; set; }
        public string RMBrandName { get; set; }
        public string RMBrandCode { get; set; }
        public string RMBrandDesc { get; set; }
        public int HSNId { get; set; }
        public string HSNCode { get; set; }
        public int TaxId { get; set; }
        public string TaxName { get; set; }
        public double TaxPer { get; set; }
        public string TaxFullName { get; set; }
        public string UserName { get; set; }
        public int UserTypeId { get; set; }
        public DateTime RMUpdateOn { get; set; }
        public int RMUpdateUser { get; set; }
        public int RMReviewStatus { get; set; }
        public DateTime RMReviewOn { get; set; }
        public int RMReviewUser { get; set; }
        public string RMUpdateUserName { get; set; }
        public string RMReviewUserName { get; set; }
        public double RMSuppMaxPrice { get; set; }
        public double POPL { get; set; }
    }

}
