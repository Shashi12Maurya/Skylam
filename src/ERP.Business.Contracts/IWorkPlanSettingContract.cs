
using ERP.Domain.Entities;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IWorkPlanSettingContract
    {
        Task<WorkPlanSettingDetails> GetWorkPlanSettingDetails();
        Task<string> Post(WorkPlanSettingDetails value);
        Task<string> Put(WorkPlanSettingDetails value);
    }
}