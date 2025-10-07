using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class ProductTaxWebhookService
    {
        private readonly IFactoryService _factoryService;

        public ProductTaxWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendProductTaxToAllFactoriesAsync(ProductTaxDetails producttax)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("ProductTax", producttax, new List<string> { "HPL", "SPL", "DLI", "BLR","KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateProductTaxToAllFactoriesAsync(ProductTaxDetails producttax)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("UpdateProductTax", producttax, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
