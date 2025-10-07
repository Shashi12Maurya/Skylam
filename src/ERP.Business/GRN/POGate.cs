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
    public class POGate : IPOGateContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public POGate(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            _httpClientFactory = httpClientFactory;
        }

        public async Task<APIPostResponse> Post(POGateEntryMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "POGateEntry", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }

        public async Task<APIPostResponse> Put(POGateEntryMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PutAsync(apiServiceUrl + "POGateEntry", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }

        public async Task<long> GetNewPoGateEntryMasterID()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/GetNewPoGateEntryMasterID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<long> GetPoGateEntryChildID()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/GetPoGateEntryChildID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }
        public async Task<List<POGateEntryMaster>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<POGateEntryMaster>>(content);
            return result;
        }
        public async Task<POGateEntryMaster> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<POGateEntryMaster>(content);
            return result;
        }
        public async Task<ViewPOMasterList> GetPOGateid(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/GetPOGateid/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewPOMasterList>(content);
            return result;
        }
        public async Task<JsonForPOGateEntryList> LoadData(POGateEntrySearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "POGateEntry/POGateEntryList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPOGateEntryList>(content);
            return result;
        }
        public async Task<string> GetSupplierList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Supplier/GetSupplierNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<POGateEntryMaster> GetPOGateEntryNo_Session(POGateEntryMaster _oPOGateEntryMaster)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oPOGateEntryMaster);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "POGateEntry/GetNewGateEntryNo", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<POGateEntryMaster>(content);
            return result;
        }
        public async Task<long> GetNewPoGateEntryFileId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/GetNewPoGateEntryFileId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content);
        }

        public async Task<List<POGateEntryFile>> GetPOGateEntryFilesList(long pogateentryid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "POGateEntry/GetPOGateEntryFilesList/" + pogateentryid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<POGateEntryFile>>(content);
            return result;
        }

        public async Task<string> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "POGateEntry/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

    }
}
