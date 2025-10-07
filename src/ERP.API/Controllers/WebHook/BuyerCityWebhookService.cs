using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class BuyerCityWebhookService
    {
        private readonly IFactoryService _factoryService;

        public BuyerCityWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendBuyerCityToAllFactoriesAsync(BuyerCityDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("BuyerCity", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR","KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateBuyerCityToAllFactoriesAsync(BuyerCityDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("UpdateBuyerCity", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
