using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public interface IImportStoreContract
    {
        Task<APIPostResponse> PostStoreExcelData(List<StoreExcelModel> values);
    }
}
