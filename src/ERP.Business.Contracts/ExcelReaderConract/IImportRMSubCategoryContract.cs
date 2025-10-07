using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportRMSubCategoryContract
    {
        Task<APIPostResponse> PostSubCategoryExcel(List<SubCategoryExcelModel> _lstSubCategoryExcelModel);
    }
}
