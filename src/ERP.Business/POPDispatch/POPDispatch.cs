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
    public class POPDispatch : IPOPDispatchContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public POPDispatch(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetBuyerList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPOPItemsForDispatch()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "popdispatch/GetPOPItemsForDispatch");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetNewDispatchNo()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "dispatch/GetNewDispatchNo/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> Post(POPDispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "popdispatch/PostPOPDispatch", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> PostCompletePOPDispatch(POPDispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "popdispatch/PostCompletePOPDispatch", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<JsonForPOPDispatchList> LoadData(POPDispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "popdispatch/POPDispatchList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPOPDispatchList>(content);
            return result;
        }
        public async Task<List<ViewPOPDispatchProductListForScanForm>> POPDispatchedProductList(long dispatchmasterid)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "popdispatch/POPDispatchedProductList/" + dispatchmasterid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPOPDispatchProductListForScanForm>>(content);
            return result;
        }
        public async Task<string> DeletePOPDispatchedProduct(long dispatchmasterid, long fitemid, int quantity, string gradecode)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "popdispatch/DeletePOPDispatchedProduct/" + dispatchmasterid.ToString() +"/"+ fitemid.ToString() + "/" + quantity.ToString()+ "?gradecode=" + gradecode);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> DeleteQR(POPDispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "popdispatch/DeleteQR", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> GetProductList(int subcategoryid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetProductList/"+ subcategoryid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetGradeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Grade/GetGradeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetDispatchMasterDetails(long buyerid, string[] orderids)
        {
            var client = _httpClientFactory.CreateClient();
            // Format orderids as a comma-separated string
            var orderIdsString = string.Join(",", orderids);

            var response = await client.GetAsync($"{apiServiceUrl}dispatch/GetDispatchMasterDetails/{buyerid}/orderids/{orderIdsString}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return content;
            }
            else
            {
                throw new Exception("Failed to fetch dispatch master details");
            }
        }

        public async Task<JsonForDispatchReportArticleWise> LoadDataDispatchReportArticleWise(DispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/DispatchReportArticleWise", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDispatchReportArticleWise>(content);
            return result;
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

        public async Task<string> DeletePOPDispatch(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "POPDispatch/DeletePOPDispatch/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPOPDispatchData(long buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "POPDispatch/GetPOPDispatchData/" + buyerid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewPOPDispatchQR>> POPDispatchedQRList(long dispatchmasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "popdispatch/POPDispatchedQRList/" + dispatchmasterid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPOPDispatchQR>>(content);
            return result;
        }
        public async Task<JsonForDispatchCompleteReportArticleWise> LoadDataDispatchCompleteReportArticleWise(DispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/DispatchCompleteReportArticleWise", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDispatchCompleteReportArticleWise>(content);
            return result;
        }
        public async Task<string> GetPOPDispatchNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POPDispatch/GetPOPDispatchNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> PostMultipleDispatch(DispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/PostMultipleDispatch", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<JsonForPOPStockList> LoadPOPStockData(POPDispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "popdispatch/POPStockList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPOPStockList>(content);
            return result;
        }
    }
}
