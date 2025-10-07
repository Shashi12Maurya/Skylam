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
    public class UnitWisePriceSetupServices : IUnitWisePriceSetupContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public UnitWisePriceSetupServices(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetAllProSubCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UnitWisePriceSetupApi/GetAllProSubCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ProductSubCategoryDetails>> GetProSubCategoryList(long subcatid)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "UnitWisePriceSetupApi/GetProSubCategoryList/" + subcatid.ToString());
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

        public async Task<List<FactoryUnitLocation>> GetUnitLocationList()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "UnitWisePriceSetupApi/GetUnitLocationList");
                if (!response.IsSuccessStatusCode)
                    return new List<FactoryUnitLocation>();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<FactoryUnitLocation>>(content);
                return result ?? new List<FactoryUnitLocation>();
            }
            catch (Exception)
            {
                return new List<FactoryUnitLocation>();
            }
        }
        public async Task<string> SaveUnitWisePrices(List<UnitWisePriceSetup> prices)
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
                var response = await client.PostAsync(apiServiceUrl + "UnitWisePriceSetupApi", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<List<ViewUnitWisePriceSetup>> GetLatestUnitWisePrices()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "UnitWisePriceSetupApi/GetLatestUnitWisePrices");

                if (!response.IsSuccessStatusCode)
                    return new List<ViewUnitWisePriceSetup>();

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<ViewUnitWisePriceSetup>>(content);

                return result ?? new List<ViewUnitWisePriceSetup>();
            }
            catch (Exception)
            {
                return new List<ViewUnitWisePriceSetup>();
            }
        }
        public async Task<string> GetSubCategoryListByCategory(long pcategoryId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductSubCategory/GetProSubCategoryList/" + pcategoryId.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetProCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductCategory/GetProCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
