using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IOperationCostContract
    {
        Task<string> GetProductCodeandNameList();
        Task<string> GetComponentList();
        Task<string> GetBranchCodeandNameList();
        Task<string> GetProcessList();
        Task<string> GetComponentList(long fitemid);
        Task<ProductionSettingDetails> GetProductionSettingDetails();
        Task<string> GetProductDetails(long fitemid);
        Task<string> PostOperationCost(List<TblOperationCost> value);
        Task<JsonForOperationCost> LoadOperationCostData(OperationCostSearch _obj);
        Task<string> GetUserList();
        Task<List<ViewOperationCost>> GetViewOperationCost(long fitemid);
        Task<APIPostResponse> Delete(long id);
        //Task<string> Delete(long id);
        Task<List<ViewOperationCost>> GetOperationCostChild(long productid);
    }
}