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
    public class SheetsPerBatchMapping : ISheetsPerBatchMappingContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public SheetsPerBatchMapping(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<string> GetCompositionTypeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "CompositionType/GetCompositionTypeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetGSMList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SheetsPerBatchMapping/GetGSMList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<APIPostResponse> Post(CH_SheetsPerBatchMapping value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "SheetsPerBatchMapping", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<List<CH_ViewSheetsPerBatchMapping>> SheetsPerBatchMappingList()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "SheetsPerBatchMapping/SheetsPerBatchMappingList");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<CH_ViewSheetsPerBatchMapping>>(content);
            return result;
        }
        public async Task<string> Delete(long BatchMappingId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "SheetsPerBatchMapping/Delete/" + BatchMappingId.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
