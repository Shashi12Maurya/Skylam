using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class BuyerWisePriceSetupServices : IBuyerWisePriceSetupContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public BuyerWisePriceSetupServices(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetUnitLocationList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BuyerWisePriceSetupApi/GetUnitLocationList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetBuyerList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BuyerWisePriceSetupApi/GetBuyerList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //    public async Task<List<ViewUnitWisePriceSetup>> GetLatestUnitWisePrices(int unitid)
        //    {
        //        try
        //        {
        //            var client = _httpClientFactory.CreateClient();
        //            var response = await client.GetAsync(apiServiceUrl + "BuyerWisePriceSetupApi/GetLatestUnitWisePrices/"+ unitid.ToString());

        //            if (!response.IsSuccessStatusCode)
        //                return new List<ViewUnitWisePriceSetup>();

        //            var content = await response.Content.ReadAsStringAsync();
        //            var result = JsonConvert.DeserializeObject<List<ViewUnitWisePriceSetup>>(content);

        //            return result ?? new List<ViewUnitWisePriceSetup>();
        //        }
        //        catch (Exception)
        //        {
        //            return new List<ViewUnitWisePriceSetup>();
        //        }
        //    }

        public async Task<List<ViewUnitWiseWithBuyerWisePrices>> GetLatestUnitWisePrices(int unitid, long BuyerId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "BuyerWisePriceSetupApi/GetLatestUnitWisePrices/" + unitid.ToString()+"/"+ BuyerId.ToString());

                if (!response.IsSuccessStatusCode)
                    return new List<ViewUnitWiseWithBuyerWisePrices>();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<ViewUnitWiseWithBuyerWisePrices>>(content);

                return result ?? new List<ViewUnitWiseWithBuyerWisePrices>();
            }
            catch (Exception)
            {
                return new List<ViewUnitWiseWithBuyerWisePrices>();
            }
        }
        public async Task<string> SaveBuyerWisePrices(List<BuyerWisePriceSetup> prices)
        {
            string result = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var myContent = JsonConvert.SerializeObject(prices);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(apiServiceUrl + "BuyerWisePriceSetupApi", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = content;
            }
            catch (Exception)
            {
                // Log exception if needed
            }
            return result;
        }
        public async Task<List<ProductSubCategoryDetails>> GetProSubCategoryList()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "BuyerWisePriceSetupApi/GetProSubCategoryList");
                if (!response.IsSuccessStatusCode)
                    return new List<ProductSubCategoryDetails>();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<ProductSubCategoryDetails>>(content);
                return result ?? new List<ProductSubCategoryDetails>();
            }
            catch (Exception)
            {
                return new List<ProductSubCategoryDetails>();
            }
        }
    }
}
