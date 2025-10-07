using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.API
{
    public class BuyerWebhookService
    {
        private readonly IFactoryService _factoryService;

        public BuyerWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        public async Task<bool> SendBuyerToAllFactoriesAsync(BuyerDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("Buyer", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }

        public async Task<bool> UpdateBuyerToAllFactoriesAsync(BuyerDetails buyer)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("UpdateBuyer", buyer, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
        public async Task<bool> SendBuyerApprovalToAllFactoriesAsync(BuyerApprovalDetails buyerApproval)
        {
            // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
            bool success = await _factoryService.SendToFactoriesAsync("BuyerApproval", buyerApproval, new List<string> { "HPL", "SPL", "DLI", "BLR", "KOL", "MOZAICLAM" });
            return success;
        }
    }
}
