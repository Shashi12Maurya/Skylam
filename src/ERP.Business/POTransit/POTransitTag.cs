using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.Domain.Entities;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;
using ERP.Business.Contracts.POTransit;

namespace ERP.Business.POTransit
{
    public class POTransitTag : IPOTransitTagContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        public POTransitTag(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<APIPostResponse> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "POTransitTag/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<TblPOTransitTag> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
          
            var response = await client.GetAsync(apiServiceUrl + "POTransitTag/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<TblPOTransitTag>(content);
            return result;
        }
        public async Task<string> Post(TblPOTransitTag value)
        {
            var client = _httpClientFactory.CreateClient();
            
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "POTransitTag", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }
        public async Task<string> Put(TblPOTransitTag value)
        {
            var client = _httpClientFactory.CreateClient();
           
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PutAsync(apiServiceUrl + "POTransitTag", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return content.Result;
        }
        public async Task<List<TblPOTransitTag>> Get()
        {
            var client = _httpClientFactory.CreateClient();
           
            var response = await client.GetAsync(apiServiceUrl + "POTransitTag");
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<TblPOTransitTag>>(content);
            return result;
        }
        public async Task<List<TblPOTransitTag>> GetPOTransitTagList(string search)
        {
            var client = _httpClientFactory.CreateClient();
           
            var response = await client.GetAsync(apiServiceUrl + "POTransitTag/Get/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<TblPOTransitTag>>(content);
            return result;
        }
        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
           var response = await client.GetAsync(apiServiceUrl + "POTransitTag/CheckDuplicate/?value=" + search);
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }
    }
}
