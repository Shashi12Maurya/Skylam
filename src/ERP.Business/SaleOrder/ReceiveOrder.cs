using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class ReceiveOrder : IReceiveOrderContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        string SPLUrl;
        string HPLUrl;
        string ApiUrlForQRData;

        public ReceiveOrder(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            this.SPLUrl = Configuration.GetValue<string>("WebApplicationSettings:SPLUrl");
            this.HPLUrl = Configuration.GetValue<string>("WebApplicationSettings:HPLUrl");
            this.ApiUrlForQRData = Configuration.GetValue<string>("WebApplicationSettings:ApiUrlForQRData");
        }

        
        public async Task<string> DispatchForDepo(string CompCode)
        {
            //http://103.205.66.8:81/skydecorapi/api/DispatchForDepo/GetDispatchListForDepo
            var ApiUrlForQRData = "";
	    var DepoId = 0;

            var client = _httpClientFactory.CreateClient();
            if (CompCode == "HPL")
            {
                ApiUrlForQRData = HPLUrl;
		        DepoId = 400;
            }
            else
            {
                ApiUrlForQRData = SPLUrl;
                //DepoId = 494;
                DepoId = 498;
                //DepoId = 195;

            }
            var response = await client.GetAsync(ApiUrlForQRData + "DispatchForDepo/GetDispatchListForDepo/"+DepoId +"/2");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewDispatchForReceiveOrder>> GetDispatchProductList(long DispatchMasterId, string CompCode)
        {
            var ApiUrlForQRData = "";
            var client = _httpClientFactory.CreateClient();
            if (CompCode == "HPL")
            {
                ApiUrlForQRData = HPLUrl;
            }
            else
            {
                ApiUrlForQRData = SPLUrl;
            }

            //var response = await client.GetAsync(ApiUrlForQRData + "DispatchForDepo/DispatchedProductList/" + DispatchMasterId.ToString());
            var response = await client.GetAsync(ApiUrlForQRData + "DispatchForDepo/DispatchedProductListWithQR/" + DispatchMasterId.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDispatchForReceiveOrder>>(content);
            return result;
        }
        public async Task<List<ViewDispatchQR>> DispatchedQRList(long dispatchmasterid, string CompCode)
        {
            var ApiUrlForQRData = "";
            var client = _httpClientFactory.CreateClient();
            if (CompCode == "HPL")
            {
                ApiUrlForQRData = HPLUrl;
            }
            else
            {
                ApiUrlForQRData = SPLUrl;
            }
            var response = await client.GetAsync(ApiUrlForQRData + "DispatchForDepo/DispatchProductWithQR/" + dispatchmasterid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDispatchQR>>(content);
            return result;
        }

        public async Task<string> GetFactoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Factory/GetFactoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetDispatchList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetDispatchNo");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetDispatchNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ReceiveOrder/GetDispatchNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }


        public async Task<string> GetRackList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "RackMaster/GetList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<long> GetNewRecvOrderMasterId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "ReceiveOrder/NewReceiveOrderMasterID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content);
        }
        public async Task<long> GetNewRecvOrderChild()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "ReceiveOrder/NewReceiveOrderChildID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }
        public async Task<string> Post(RecvOrderModel value)
        {
            string result = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "ReceiveOrder", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<JsonForReceiveOrder> LoadData(DispatchSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ReceiveOrder/ViewReceiveOrderDetailsList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForReceiveOrder>(content);
            return result;
        }

        public async Task<string> GetRecvOrderMasterIds()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Dispatch/GetDispatchNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewReceiveOrderChildList>> GetRecvOrderList(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ReceiveOrder/GetReceiveOrderChildList/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewReceiveOrderChildList>>(content);
            return result;
        }
  

        public async Task<string> PostProductOpStockDetails(List<ProductOpStockDetails> value)
        {
            string result = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "ReceiveOrder/PostProductOpStockDetails", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> GetDispatchIds(long factoryid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ReceiveOrder/GetDispatchIds/" + factoryid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
