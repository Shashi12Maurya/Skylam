using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities
{
    public class ProductLedgerSearch : DataTablesSearchOptions
    {
        public long ProductTypeId { get; set; }
        public long FItemCategory_ID { get; set; }
        public long FItemSubCategory_ID { get; set; }
        public long FItemId { get; set; }
        public string Code { get; set; }
        public long BuyerId { get; set; }
        public string PartyCode { get; set; }

        public int ChkCreateDateFromInt { get; set; }
        public DateTime? CreateDateFrom { set; get; }

        public int ChkCreateDateToInt { get; set; }
        public DateTime? CreateDateTo { set; get; }

        public long QCPointID { get; set; }
        public string SampleCode { get; set; }
        public int BrandId { get; set; }
        public int ProductStatusId { get; set; }
        public int FinishId { get; set; }
        public int ThicknessId { get; set; }
        public string MasterCode { get; set; }
        public int ColorId { get; set; }
        public string ShortName { get; set; }
        public int ProductPremiumTypeId { get; set; }
        public long RItem_ID { get; set; }
        public long ErrorCodeId { get; set; }

    }

}

