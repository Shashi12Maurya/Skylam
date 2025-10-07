using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IImportTaxContract
    {
        Task<APIPostResponse> PostTaxExcel(List<TaxExcelModel> _lstTaxExcelModel);

    }
}
