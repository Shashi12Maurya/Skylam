using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportHSNContract
    {
        Task<APIPostResponse> PostHSNExcel(List<HSNExcelModel> _lstHSNExcelModel);
    }
}
