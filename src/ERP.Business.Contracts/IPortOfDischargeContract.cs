using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPortOfDischargeContract
    {
        Task<List<PortOfDischargeDetails>> Get();
        Task<PortOfDischargeDetails> Get(int id);
        Task<List<PortOfDischargeDetails>> GetPortOfDischargeList(string search);
        Task<int> CheckDuplicate(string value);
        Task<string> Post(PortOfDischargeDetails value);
        Task<string> Put(PortOfDischargeDetails value);
        Task<string> Delete(int id);

    }
}