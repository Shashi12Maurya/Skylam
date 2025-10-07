using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IWPContract
    {
        Task<WorkPlanSettingDetails> GetNewPlanNO();
        Task<string> Post(WorkPlanMaster value);
        Task<string> Put(WorkPlanMaster value);
        Task<JsonForWP> LoadWorkPlanData(WorkPlanSearch _obj);
        Task<string> GetMonthList();
        Task<string> GetYearList();
        Task<string> GetProCategoryList();
        Task<List<ViewProductForList>> GetProductList(int categoryid);
        Task<APIPostResponse> Delete(long id);
        Task<ViewWorkPlan> Get(long id);
        Task<List<ViewWorkPlan>> GetWorkPlanChild(long id);
    }
}