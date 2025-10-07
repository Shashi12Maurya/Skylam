using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class BuyerStateWebhookService
    {
        private readonly IFactoryService _factoryService;

        public BuyerStateWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendBuyerStateToAllFactoriesAsync(BuyerStateDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("BuyerState", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR","KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateBuyerStateToAllFactoriesAsync(BuyerStateDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("UpdateBuyerState", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
