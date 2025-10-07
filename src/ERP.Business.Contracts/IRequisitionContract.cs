
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IRequisitionContract
    {
        //workplan bom
        Task<string> GetPlanNoList();
        Task<string> GetUserBranchList();
        Task<List<ViewWPListForRequisition>> GetWorkPlanRMDetails(long planid);
 
        Task<APIPostResponse> SaveRequisition(TblWPRequisitionMaster value);
        Task<TblWPRequisitionMaster> NewWPRequisitionDetails();
        Task<ViewWorkPlan> GetViewWorkPlan(long planid);
        Task<JsonForRequisitionList> LoadDataOfRequisition(RequisitionSearch _obj);
        Task<List<ViewWPRequisitionDetailsList>> GetRequisitionDetailsList(long id);
        Task<string> PutRequisitionCancelStatus(long id);
    }
}