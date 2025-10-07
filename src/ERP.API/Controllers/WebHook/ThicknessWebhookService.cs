using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ThicknessWebhookService
{
    private readonly IFactoryService _factoryService;

    public ThicknessWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendThicknessToAllFactoriesAsync(ThicknessDetails thickness)
    {
        // Use the FactoryService to send the product to all factories via the "Thickness"
        bool success = await _factoryService.SendToFactoriesAsync("Thickness", thickness);
        return success;
    }

    public async Task<bool> UpdateThicknessToAllFactoriesAsync(ThicknessDetails thickness)
    {
        // Use the FactoryService to send the thickness to all factories via the "thickness"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateThickness", thickness);
        return success;
    }
}
