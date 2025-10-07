
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ICarpenterDashBoardContract
    {
        Task<CarpenterDashBoardModel> GetCarpenterDashboard();
        Task<List<CarpenterListModel>> LoadCarpenterData(CarpenterSearch _obj);
    }
}