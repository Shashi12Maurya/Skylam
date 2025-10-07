using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductUnitWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductUnitWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductUnitToAllFactoriesAsync(ProductUnitDetails unit)
    {
        // Use the FactoryService to send the product to all factories via the "Product"
             bool success = await _factoryService.SendToFactoriesAsync("ProductUnit", unit);
        return success;
    }

    public async Task<bool> UpdateProductUnitToAllFactoriesAsync(ProductUnitDetails unit)
    {
        // Use the FactoryService to send the product to all factories via the "Product"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductUnit", unit);
        return success;
    }
}
