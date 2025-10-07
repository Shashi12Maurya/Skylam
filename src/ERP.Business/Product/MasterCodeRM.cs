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
    public class MasterCodeRM : IMasterCodeRMContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public MasterCodeRM(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }


        public async Task<string> GetItemCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetItemCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewMasterCodeRMList>> GetMasterCodeList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "MasterCodeRM/GetMasterCodeList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewMasterCodeRMList>>(content);
            return result;
        }
        public async Task<string> GetRawMaterialList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Product/GetRawMaterialList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<long> GetMasterCodeRMId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "MasterCodeRM/GetMasterCodeRMId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }
        public async Task<string> Post(TblMasterCodeRM value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "MasterCodeRM", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> Put(TblMasterCodeRM value)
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
                var response = await client.PutAsync(apiServiceUrl + "MasterCodeRM", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
    }
}
