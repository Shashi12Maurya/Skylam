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
    public class MetalPart : IMetalPartContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public MetalPart(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<int> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "metalpart/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<int> GetNewMetalPartId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "metalpart/GetNewMetalPartId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<MetalPartDetails> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "metalpart/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<MetalPartDetails>(content);
            return result;
        }

        public async Task<string> Post(MetalPartDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "metalpart", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> Put(MetalPartDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "metalpart", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<List<MetalPartDetails>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "metalpart");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<MetalPartDetails>>(content);
            return result;
        }

        public async Task<List<MetalPartDetails>> GetMetalPartList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "metalpart/GetMetalPartList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<MetalPartDetails>>(content);
            return result;
        }

        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "metalpart/CheckDuplicate/?value=" + search);
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }
    }
}
