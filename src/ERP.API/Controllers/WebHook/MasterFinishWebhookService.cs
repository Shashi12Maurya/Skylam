using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class MasterFinishWebhookService
{
    private readonly IFactoryService _factoryService;

    public MasterFinishWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendMasterFinishToAllFactoriesAsync(TblMasterFinish MasterFinish)
    {
        // Use the FactoryService to send the finish to all factories via the "MasterFinish"
        bool success = await _factoryService.SendToFactoriesAsync("MasterFinish", MasterFinish);
        return success;
    }

    public async Task<bool> UpdateMasterFinishToAllFactoriesAsync(TblMasterFinish MasterFinish)
    {
        // Use the FactoryService to send the finish to all factories via the "MasterFinish"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateMasterFinish", MasterFinish);
        return success;
    }
}
