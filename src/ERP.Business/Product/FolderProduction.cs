using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class FolderProduction : IFolderProductionContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public FolderProduction(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

       

        public async Task<int> GetNewProductOpStockId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FolderProduction/GetNewProductOpStockId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        

        public async Task<string> Post(TblFolderProduction value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "FolderProduction", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> GetProductForFolder()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FolderProduction/GetProductForFolder");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRackList(long storeid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rackmaster/GetStoreRackList/" + storeid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetUserList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "User/GetUser");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetBrandList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Brand/GetBrand");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetFinishList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/FinishMetalList");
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
        public async Task<string> GetAllProSubCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductSubCategory/GetAllProSubCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetProductStatusList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetProductStatusList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetThicknessList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Thickness/GetListThickness");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetItemCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetItemCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetMasterFinishList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/GetMasterFinishList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForFolderStockList> LoadData(FolderPromotionalSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "FolderProduction/FolderStockList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForFolderStockList>(content);
            return result;
        }
        public async Task<JsonForProductionList> ProductionLoadData(FolderPromotionalSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "FolderProduction/GetFolderProductionList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionList>(content);
            return result;
        }
        //public async Task<List<ViewProductOpStockDetails>> QRCodeDetails(string BatchNo, long rackid, long productid, string gradecode)
        //{
        //    var client = _httpClientFactory.CreateClient();

        //    var response = await client.GetAsync(apiServiceUrl + "FolderProduction/GetProductOPStockQRPrintBatchWise/" + rackid + "/" + productid + "?BatchNo=" + BatchNo.ToString() + "&gradecode=" + gradecode.ToString());
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewProductOpStockDetails>>(content);
        //    return result;
        //}
        public async Task<string> GetProductList(long subcategoryid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "product/GetProductList/" + subcategoryid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

    }
}
