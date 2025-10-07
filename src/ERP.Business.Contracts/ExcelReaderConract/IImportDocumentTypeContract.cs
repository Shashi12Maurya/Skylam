using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportDocumentTypeContract
    {
      
        Task<APIPostResponse> PostDocumentTypeExcel(List<DocumentTypeExcelModel> values);
    }
}
