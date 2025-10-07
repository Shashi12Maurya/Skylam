using ERP.Domain.Entities;
using ERP.Domain.Entities.ExcelReaderModels;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class ImportComponentStock : IImportComponentStockContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public ImportComponentStock(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            _httpClientFactory = httpClientFactory;
        }
        public async Task<APIPostResponse> PostComponentStockExcel(List<ComponentStockExcelModel> values)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(values);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "importcomponentstock/PostComponentStockExcel", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<string> GetStoreList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "StoreMaster/GetStoreList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

    } 
}
