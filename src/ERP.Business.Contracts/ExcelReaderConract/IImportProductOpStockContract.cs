using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportProductOpStockContract
    {

        Task<APIPostResponse> PostProductOPStockExcel(List<ProductOpStockExcelModel> values);
        Task<APIPostResponse> PostDailyQCExcel(List<ProductOpStockExcelModel> values);
    }
}
