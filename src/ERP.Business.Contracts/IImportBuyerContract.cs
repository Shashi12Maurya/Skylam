using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportBuyerContract
    {
        Task<APIPostResponse> PostBuyerExcelData(List<BuyerExcelModel> values);
        Task<string> GetTradeTypeList();
        Task<string> GetPartyTypeList();
    }
}
