
using ERP.Domain.Entities;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IGRNSettingContract
    {
        Task<string> Post(GRNSetUp value);
        Task<string> Put(GRNSetUp value);
        Task<GRNSetUp> Get();
    }
}