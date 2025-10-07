
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMMinMaxLevelContract
    {
        Task<List<RMConsumptionDetail>> RMMinimumLevelReport(RMMinMaxLevelSearch _Obj);
        Task<string> GetCategoryList();
        Task<string> GetSubCategoryList(int categoryId);
    }
}