using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public interface IFactoryService
    {
        Task<bool> SendToFactoriesAsync(string urlKey, object entity, List<string> selectedFactoryKeys = null);
        //Task<bool> SenddispatchToFactoriesAsync(string endpointKey, string urlKey, object entity, List<string> selectedFactoryKeys = null);
    }
}
