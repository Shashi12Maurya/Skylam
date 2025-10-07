using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportRMSizeContract
    {
        Task<APIPostResponse> PostSizeExcel(List<ProductSizeExcelModel> _lstProductSizeExcelModel);

    }
}
