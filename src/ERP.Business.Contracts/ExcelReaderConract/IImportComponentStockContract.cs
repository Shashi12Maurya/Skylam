using ERP.Domain.Entities;
using ERP.Domain.Entities.ExcelReaderModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportComponentStockContract
    {
        
        Task<APIPostResponse> PostComponentStockExcel(List<ComponentStockExcelModel> values);
        Task<string> GetStoreList();
    }
}
