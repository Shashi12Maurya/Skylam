using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IModeOfShipmentContract
    {
        Task<List<ModeOfShipmentDetails>> Get();
        Task<ModeOfShipmentDetails> Get(long id);
        Task<List<ModeOfShipmentDetails>> GetModeOfShipmentList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(ModeOfShipmentDetails value);
        Task<string> Put(ModeOfShipmentDetails value);
        Task<long> Delete(long id);
    }
}