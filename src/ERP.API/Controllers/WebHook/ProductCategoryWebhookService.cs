using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductCategoryWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductCategoryWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductCategoryToAllFactoriesAsync(ProductCategoryDetails category)
    {
        // Use the FactoryService to send the category to all factories via the "category"
        bool success = await _factoryService.SendToFactoriesAsync("ProductCategory", category);
        return success;
    }

    public async Task<bool> UpdateProductCategoryToAllFactoriesAsync(ProductCategoryDetails category)
    {
        // Use the FactoryService to send the category to all factories via the "category"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductCategory", category);
        return success;
    }
}
