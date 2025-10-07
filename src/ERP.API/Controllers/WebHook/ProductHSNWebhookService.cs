using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ProductHSNWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductHSNWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductHSNToAllFactoriesAsync(ProductHSNDetails hsn)
    {
        // Use the FactoryService to send the product to all factories via the "hsn"
        bool success = await _factoryService.SendToFactoriesAsync("ProductHSN", hsn, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
        return success;
    }

    public async Task<bool> UpdateProductHSNToAllFactoriesAsync(ProductHSNDetails hsn)
    {
        // Use the FactoryService to send the thickness to all factories via the "hsn"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductHSN", hsn, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
        return success;
    }
}
