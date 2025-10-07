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
    public class GatePass : IGatePassContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public GatePass(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        //GatePass
        public async Task<string> BuyerList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "buyer/BuyerList");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<string> GetGatePassNoList(long buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.ConnectionClose = true;
            var response = await client.GetAsync(apiServiceUrl + "GatePass/GatePassList/" + buyerid);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
       

        public async Task<string> GatePassTypeList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "GatePass/GatePassTypeList");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
       
        public async Task<long> GetNewGatePassMasterID()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "GatePass/NewGatePassMasterID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); 
        }
        public async Task<long> GetNewGatePassChildID()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "GatePass/NewGatePassChildID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }
        public async Task<TblGatePassMaster> Get_GatePass_Session(TblGatePassMaster _oTblGatePassMaster)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oTblGatePassMaster);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "GatePass/Get_GatePass_Session", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<TblGatePassMaster>(content);
            return result;
        }

        public async Task<long> CheckDuplicateGatePass(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "GatePass/CheckDuplicateGatePass/" + id);
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<APIPostResponse> Post(TblGatePassMaster value)
        {
            APIPostResponse aPIPostResponse =new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "GatePass", byteContent);
                var content = await   response.Content.ReadAsStringAsync();
                aPIPostResponse = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (aPIPostResponse);
        }

    
      
        public async Task<string> DeleteGatePass(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "GatePass/DeleteGatePass/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }

        public async Task<string> GetSupplierNameList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "supplier/GetSupplierNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForViewGatePassList> ViewGatePassList(GatePassSearch SO)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(SO);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "GatePass/ViewGatePassList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForViewGatePassList>(content);
            return result;
        }
        public async Task<string> GetRMList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/GetRMList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
