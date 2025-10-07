using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class BuyerCountryWebhookService
    {
        private readonly IFactoryService _factoryService;

        public BuyerCountryWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendBuyerCountryToAllFactoriesAsync(BuyerCountryDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("BuyerCountry", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR","KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateBuyerCountryToAllFactoriesAsync(BuyerCountryDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("UpdateBuyerCountry", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
