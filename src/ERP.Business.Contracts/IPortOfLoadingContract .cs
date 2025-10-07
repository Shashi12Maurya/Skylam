using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPortOfLoadingContract
    {
        Task<List<PortOfLoadingDetails>> Get();
        Task<PortOfLoadingDetails> Get(int id);
        Task<List<PortOfLoadingDetails>> GetPortOfLoadingList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(PortOfLoadingDetails value);
        Task<string> Put(PortOfLoadingDetails value);
        Task<string> Delete(int id);

    }
}