using ERP.API;
using ERP.Domain.Entities;
using System.Threading.Tasks;

public class ProductSubCategoryWebhookService
{
    private readonly IFactoryService _factoryService;

    public ProductSubCategoryWebhookService(IFactoryService factoryService)
    {
        _factoryService = factoryService;
    }

    public async Task<bool> SendProductSubCategoryToAllFactoriesAsync(ProductSubCategoryDetails subcategory)
    {
        // Use the FactoryService to send the size to all factories via the "size"
        bool success = await _factoryService.SendToFactoriesAsync("ProductSubCategory", subcategory);
        return success;
    }

    public async Task<bool> UpdateProductSubCategoryToAllFactoriesAsync(ProductSubCategoryDetails subcategory)
    {
        // Use the FactoryService to send the size to all factories via the "size"
        bool success = await _factoryService.SendToFactoriesAsync("UpdateProductSubCategory", subcategory);
        return success;
    }
}
