using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportRMCategoryContract
    {
        Task<APIPostResponse> PostCategoryExcel(List<CategoryExcelModel> _lstCategoryExcelModel);

    }
}
