
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface ITankDippingContract
    {
        Task<List<CH_CompositionType>> CompositionTypeList();
        Task<List<CH_ViewTankDipping>> GetTankDippingDetails();
        Task<int> GetNewTankDippingId();
        Task<APIPostResponse> Post(List<CH_TankDipping> value);
        Task<JsonForTankDippingList> LoadData(CH_TankDippingSearch _obj);
        Task<string> GetCompositionList();
        Task<string> Delete(int id);
    }
}