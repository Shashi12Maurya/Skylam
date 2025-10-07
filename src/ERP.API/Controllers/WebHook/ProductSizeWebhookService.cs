using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductSizeWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductSizeWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductSizeToAllFactoriesAsync(ProductSizeDetails size)
    {
        // Use the FactoryService to send the size to all factories via the "size"
        bool success = await _factoryService.SendToFactoriesAsync("ProductSize", size);
        return success;
    }

    public async Task<bool> UpdateProductSizeToAllFactoriesAsync(ProductSizeDetails size)
    {
        // Use the FactoryService to send the size to all factories via the "size"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductSize", size);
        return success;
    }
}
