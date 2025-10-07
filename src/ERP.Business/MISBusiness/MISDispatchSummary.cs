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
    public class MISDispatchSummary : IMISDispatchSummaryContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public MISDispatchSummary(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<string> GetBuyerList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewDispatchSummaryDateBuyerWise>> GetDispatchDateBuyerWise(MISSearch _osearch)
        {
            List<ViewDispatchSummaryDateBuyerWise> result = new List<ViewDispatchSummaryDateBuyerWise>();
            using (HttpClient client = new HttpClient())
            {
                var myContent = JsonConvert.SerializeObject(_osearch);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(apiServiceUrl + "MISDispatchSummary/GetDispatchDateBuyerWisePrint", byteContent);
                var content = await response.Content.ReadAsStringAsync();

                result = JsonConvert.DeserializeObject<List<ViewDispatchSummaryDateBuyerWise>>(content);
            }
            return result;
        }


    }
}
