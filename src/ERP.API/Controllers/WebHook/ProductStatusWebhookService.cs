using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class ProductStatusWebhookService
    {
        private readonly IFactoryService _factoryService;

        public ProductStatusWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendProductStatusToAllFactoriesAsync(ProductStatus productstatus)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("ProductStatus", productstatus, new List<string> { "HPL", "SPL", "DLI", "BLR","KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateProductStatusToAllFactoriesAsync(ProductStatus productstatus)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("ProductStatus", productstatus, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
