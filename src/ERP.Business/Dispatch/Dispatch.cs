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
    public class Dispatch : IDispatchContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Dispatch(IConfiguration configuration, IHttpClientFactory httpClientFactory)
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
        public async Task<string> GetNewDispatchNo()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "dispatch/GetNewDispatchNo/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> Post(DispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/PostDispatch", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> PostCompleteDispatch(DispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DispatchAPIForCarpenterApp/PostCompleteDispatch", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<JsonForDispatchList> LoadData(DispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/DispatchList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDispatchList>(content);
            return result;
        }
        public async Task<List<ViewDispatchProductListForScanForm>> DispatchedProductList(long dispatchmasterid)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "dispatch/DispatchedProductList/" + dispatchmasterid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDispatchProductListForScanForm>>(content);
            return result;
        }
        public async Task<string> DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity,int userid, string gradecode)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "Dispatch/DeleteDispatchedProduct/" + dispatchmasterid.ToString() +"/"+ fitemid.ToString() + "/" + quantity.ToString()+ "/" + userid.ToString() + "?gradecode=" + gradecode);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> DeleteQR(DispatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "dispatch/DeleteQR", byteContent);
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
        public async Task<string> GetDispatchMasterDetails(long buyerid, long orderid)
        {
            var client = _httpClientFactory.CreateClient();

            //var response = await client.GetAsync(apiServiceUrl + "dispatch/GetDispatchMasterDetails/" + buyerid.ToString() + "?orderids=" + orderids);
            var response = await client.GetAsync(apiServiceUrl + "dispatch/GetDispatchMasterDetails/" + buyerid.ToString() + "/" + orderid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //public async Task<string> GetDispatchMasterDetails(long buyerid, long[] orderids)
        //{
        //    var client = _httpClientFactory.CreateClient();

        //    var response = await client.GetAsync(apiServiceUrl + "dispatch/GetDispatchMasterDetails/" + buyerid.ToString() + "/orderids/" + orderids);
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}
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

        public async Task<string> GetSaleOrderList(long BuyerId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetOrderNoList/" + BuyerId.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //public async Task<List<ViewSaleOrderDetails>> GetOrderDetails(long orderid)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    //string searchkey = "?";
        //    //for (int i = 0; i < orderids.Length; i++)
        //    //{
        //    //    searchkey += "orderids=" + orderids[i].ToString() + "&";
        //    //}
        //    //var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetOrderDetails/" + searchkey.ToString());
        //    var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetOrderDetails/" + orderid.ToString());
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewSaleOrderDetails>>(content);
        //    return result;
        //}
        //public async Task<List<ViewBalanceOrderWithScanQty>> GetOrderDetails(long orderid)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetOrderDetails/" + orderid.ToString());
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewBalanceOrderWithScanQty>>(content);
        //    return result;
        //}

        public async Task<List<ViewBalanceOrderWithDispatchQty>> GetOrderDetails(long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetOrderDetails/" + orderid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBalanceOrderWithDispatchQty>>(content);
            return result;
        }
        public async Task<string> FillProduct(long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            //string searchkey = "?";
            //for (int i = 0; i < orderids.Length; i++)
            //{
            //    searchkey += "orderids=" + orderids[i].ToString() + "&";
            //}
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/FillProduct/" + orderid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> DeleteDispatch(long id,int userid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "Dispatch/DeleteDispatch/" + id.ToString() +"/"+ userid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetDispatchData(long buyerid, long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetDispatchData/" + buyerid.ToString() +"/"+ orderid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewDispatchQR>> DispatchedQRList(long dispatchmasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "dispatch/DispatchedQRList/" + dispatchmasterid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDispatchQR>>(content);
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
        public async Task<string> GetDispatchNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetDispatchNoList");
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
        public async Task<string> GetCurrStock(long productid, string grade)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetCurrStock/" + productid.ToString() + "?grade=" + grade.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
