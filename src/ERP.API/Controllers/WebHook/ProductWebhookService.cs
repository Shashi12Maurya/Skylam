using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductToAllFactoriesAsync(ProductDetails product)
    {
        // Use the FactoryService to send the product to all factories via the "Product"
             bool success = await _factoryService.SendToFactoriesAsync("Product", product);
        return success;
    }

    public async Task<bool> UpdateProductToAllFactoriesAsync(ProductDetails product)
    {
        // Use the FactoryService to send the product to all factories via the "Product"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProduct", product);
        return success;
    }
}
