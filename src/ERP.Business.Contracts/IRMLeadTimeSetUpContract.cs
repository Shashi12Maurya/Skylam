using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRMLeadTimeSetUpContract
    {
        //Task<string> PostCategoryWiseLeadTime(List<TblRMLeadTimeSetUp> values);
        //Task<string> PostRMWiseLeadTime(List<TblRMLeadTimeSetUp> values);
        Task<string> PostLeadTimeSetup(List<TblRMLeadTimeSetUp> values);
        Task<TblRMLeadTimeSetUp> Get(int id);
        Task<List<TblRMLeadTimeSetUp>> GetLeadTimeSetupList(string search);
        Task<List<RMCategory>> GetRMCategoryList();
        Task<string> GetCategoryList();
        Task<List<ViewRItemShow>> GetRMListByCategory(int categoryId);
        Task<List<ViewCategoryWiseLeadTimeSetUp>> GetCategoryWiseLeadTime();
        Task<List<ViewRMWiseLeadTimeSetUp>> GetRMWiseLeadTimeByCategory(long categoryId);
    }
}