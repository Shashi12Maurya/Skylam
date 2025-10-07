using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportStyleContract
    {
        Task<APIPostResponse> PostStyleExcel(List<StyleExcelModel> _lstStyleExcelModel);
    }
}
