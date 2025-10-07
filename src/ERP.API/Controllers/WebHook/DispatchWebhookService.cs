using ERP.API;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ERP.API.DispatchWebhookService;

namespace ERP.API
{
    public class DispatchWebhookService
	{
        private readonly IFactoryService _factoryService;

        public DispatchWebhookService(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }
         
        

        public async Task<bool> SendDispatchToAllFactoriesAsync(string baseUrl, string dbName, DispatchMaster dispatchData)
        {
            var factories = new List<string> { dbName };

            bool success = await _factoryService.SendToFactoriesAsync("BarcodeToAppEndPoint",
              
                dispatchData,
                factories
            );

            return success;
        }

    }
}
