using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportProductContract
    {
        Task<APIPostResponse> PostProductExcel(List<ProductExcelModel> _lstProductExcelModel);
    }
}
