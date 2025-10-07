using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportProductOPExcelContract
    {
        Task<APIPostResponse> PostUploadProductOPExcel(List<ProductOPExcelModel> values);
    }
}
