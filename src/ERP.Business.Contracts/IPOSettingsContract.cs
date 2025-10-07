
using ERP.Domain.Entities;
using System.Threading.Tasks;

namespace ERP.Business.Contracts
{
    public interface IPOSettingsContract
    {
        Task<string> Post(POSettingsDetails value);
        Task<string> Put(POSettingsDetails value);
        Task<POSettingsDetails> Get();
    }
}