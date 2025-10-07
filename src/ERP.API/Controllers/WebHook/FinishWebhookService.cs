using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class FinishWebhookService
{
    private readonly IFactoryService _factoryService;

    public FinishWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendFinishToAllFactoriesAsync(FinishMetalDetails finish)
    {
        // Use the FactoryService to send the finish to all factories via the "finish"
        bool success = await _factoryService.SendToFactoriesAsync("Finish", finish);
        return success;
    }

    public async Task<bool> UpdateFinishToAllFactoriesAsync(FinishMetalDetails finish)
    {
        // Use the FactoryService to send the finish to all factories via the "finish"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateFinish", finish);
        return success;
    }
}
