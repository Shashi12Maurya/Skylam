
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ISheetsPerBatchMappingContract
    {
        Task<string> GetCompositionTypeList();
        Task<string> GetGSMList();
        Task<APIPostResponse> Post(CH_SheetsPerBatchMapping value);
        Task<List<CH_ViewSheetsPerBatchMapping>> SheetsPerBatchMappingList();
        Task<string> Delete(long BatchMappingId);
    }
}