using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class ImportStoreKeepingExcel : IImportStoreKeepingContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public ImportStoreKeepingExcel(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            _httpClientFactory = httpClientFactory;
        }
        public async Task<APIPostResponse> PostStoreKeepingExcel(List<StoreKeepingExcelModel> values)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(values);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "ImportStoreKeeping/PostStoreKeepingExcel", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;

        }
    }
}
