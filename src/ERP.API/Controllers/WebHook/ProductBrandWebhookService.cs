using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductBrandWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductBrandWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductBrandToAllFactoriesAsync(BrandDetails brand)
    {
        // Use the FactoryService to send the brand to all factories via the "brand"
        bool success = await _factoryService.SendToFactoriesAsync("ProductBrand", brand);
        return success;
    }

    public async Task<bool> UpdateProductBrandToAllFactoriesAsync(BrandDetails brand)
    {
        // Use the FactoryService to send the brand to all factories via the "brand"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductBrand", brand);
        return success;
    }
}
