using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportRawMaterialContract
    {
        Task<APIPostResponse> PostRawMaterialExcel(List<RawMaterialExcelModel> _lstRawMaterialExcelModel);

    }
}
