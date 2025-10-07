using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportMenuCategoryContract
    {
        Task<APIPostResponse> PostMenuCategoryExcel(List<MenuCategoryExcelModel> _lstMenuCategoryExcelModel);
    }
}
