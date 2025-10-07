using ERP.Domain.Entities;
using ERP.Domain.Entities.ExcelReaderModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportComponentContract
    {
        
        Task<APIPostResponse> PostComponentExcel(List<ComponentExcelModel> values);
    }
}
