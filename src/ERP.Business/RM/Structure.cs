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
    public class Structure : IStrucureContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Structure(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<int> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "structure/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<int> GetNewStructureId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "structure/GetNewStructureId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<StructureDetails> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "structure/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<StructureDetails>(content);
            return result;
        }

        public async Task<string> Post(StructureDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "structure", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> Put(StructureDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "structure", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<List<StructureDetails>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "structure");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<StructureDetails>>(content);
            return result;
        }

        public async Task<List<StructureDetails>> GetStructureList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "structure/GetStructureList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<StructureDetails>>(content);
            return result;
        }

        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "structure/CheckDuplicate/?value=" + search);
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }
    }
}
