
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMConsumptionContract
	{
        Task<string> GetCategoryList();
        Task<List<ViewRMConsumptionList>> GetRMCategoryDetail(long id);
        Task<string> SaveRMConsumption(List<TblRMConsumption> value);
        Task<string> Put(List<TblRMConsumption> value);
    }
}