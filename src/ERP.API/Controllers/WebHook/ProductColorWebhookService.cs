using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ProductColorWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductColorWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductColorToAllFactoriesAsync(ProductColorDetails color)
    {
        // Use the FactoryService to send the color to all factories via the "color"
        bool success = await _factoryService.SendToFactoriesAsync("ProductColor", color, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
        return success;
    }

    public async Task<bool> UpdateProductColorToAllFactoriesAsync(ProductColorDetails color)
    {
        // Use the FactoryService to send the color to all factories via the "color"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductColor", color, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
        return success;
    }
}
