using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.Domain.Entities;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using ERP.Business.Contracts.POTransit;
using Newtonsoft.Json.Linq;

namespace ERP.Business.POTransit
{
    public class POTracking : IPOTrackingContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public POTracking(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<APIPostResponse> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
           var response = await client.DeleteAsync(apiServiceUrl + "POTracking/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<TblPOTracking> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
           
            var response = await client.GetAsync(apiServiceUrl + "POTracking/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<TblPOTracking>(content);
            return result;
        }
        public async Task<string> Post(TblPOTracking value)
        {
            var client = _httpClientFactory.CreateClient();
            
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "POTracking", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }
        public async Task<string> Put(TblPOTracking value)
        {
            var client = _httpClientFactory.CreateClient();
            
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PutAsync(apiServiceUrl + "POTracking", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }

        public async Task<List<ViewPOTracking>> GetPOTrackingList(POSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();
            
            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "POTracking/GetPOTrackingList", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ViewPOTracking>>(content);
            return result;
        }
        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
           var response = await client.GetAsync(apiServiceUrl + "POTracking/CheckDuplicate/?value=" + search);
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<string> GetSupplierList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Supplier/GetSupplierNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPONoList(long suppid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POTracking/GetPONoList/" + suppid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPOTransitTagList(long poid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POTracking/GetPOTransitTagList/" + poid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPOTransitTagListForEdit(long poid, long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "POTracking/GetPOTransitTagListForEdit/" + poid.ToString()+"/"+ id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
