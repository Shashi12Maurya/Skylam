using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.Domain.Entities;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using ERP.Business.Contracts.SPLHProduction;

namespace ERP.Business
{
    public class Worker : IWorkerContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Worker(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<List<WorkerDetails>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "worker");
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<WorkerDetails>>(content);
            return result;
        }
        public async Task<WorkerDetails> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "worker/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<WorkerDetails>(content);
            return result;
        }
        public async Task<int> GetNewWorkerId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "worker/GetNewWorkerId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }
        public async Task<List<ViewWorker>> GetWorkerList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "Worker/GetWorkerList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ViewWorker>>(content);
            return result;
        }
        public async Task<string> GetWProfileList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "Worker/GetWProfileList/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "Worker/CheckDuplicate/?value=" + search.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }
        public async Task<string> Post(WorkerDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "Worker", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }
        public async Task<string> Put(WorkerDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PutAsync(apiServiceUrl + "Worker", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }

        //public async Task<int> Delete(int id)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.DeleteAsync(apiServiceUrl + "Worker/Delete/" + id.ToString());
        //    var content = await response.Content.ReadAsStringAsync();

        //    return Convert.ToInt16(content);
        //}
        public async Task<string> GetContractorList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "contractor/GetContractorList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
