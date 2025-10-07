using ERP.API;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API
{
    public class OrderWebhookService
    {
        private readonly IFactoryService _factoryService;

        public OrderWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        //public async Task<bool> SendOrderToAllFactoriesAsync(SaleOrderMaster saleorder)
        //{
        //    // Use the FactoryService to send the buyer data to all factories via the "BuyerUrl"
        //    bool success = await _factoryService.SendToFactoriesAsync("SaleOrder", saleorder, new List<string> { "HPL"});
        //    return success;
        //}
        public async Task<bool> SendOrderToAllFactoriesAsync(SaleOrderMaster saleorder)
        {
            bool success = false;

            switch (saleorder.FactoryId)
            {
                case 1:
                    // Special case for SPL transfer
                    success = await _factoryService.SendToFactoriesAsync("SaleOrder", saleorder, new List<string> { "SPL" });
                    break;
                case 3:
                    // Special case for HPL transfer
                    success = await _factoryService.SendToFactoriesAsync("SaleOrder", saleorder, new List<string> { "HPL" });
                    break;
            }

            return success;
        }

        public async Task<bool> SendOrderCloseToAllFactoriesAsync(OrderSheetClose ordersheetclose)
        {
            bool success = false;
            switch (ordersheetclose.FactoryId)
            {
                case 1:
                    // Special case for HPL transfer
                    success = await _factoryService.SendToFactoriesAsync("OrderClose", ordersheetclose, new List<string> { "SPL" });
                    break;
                case 3:
                    // Special case for HPL transfer
                    success = await _factoryService.SendToFactoriesAsync("OrderClose", ordersheetclose, new List<string> { "HPL" });
                    break;
            }
            return success;
        }

        public async Task<bool> SendOrderCancelToAllFactoriesAsync(SaleOrderMaster order)
        {
            bool success = false;
            switch (order.FactoryId)
            {
                case 1:
                    success = await _factoryService.SendToFactoriesAsync("OrderCancel", order, new List<string> { "SPL" });
                    break;
                case 3:
                    success = await _factoryService.SendToFactoriesAsync("OrderCancel", order, new List<string> { "HPL" });
                    break;
            }
            return success;
        }

    }
}
