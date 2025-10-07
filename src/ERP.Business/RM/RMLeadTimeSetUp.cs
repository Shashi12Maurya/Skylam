using ERP.Business.Contracts;
using ERP.Domain.Entities;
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
    public class RMLeadTimeSetUpServices : IRMLeadTimeSetUpContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string apiServiceUrl;

        public RMLeadTimeSetUpServices(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            apiServiceUrl = configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        //public async Task<string> PostCategoryWiseLeadTime(List<TblRMLeadTimeSetUp> values)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var json = JsonConvert.SerializeObject(values);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    var response = await client.PostAsync(apiServiceUrl + "RMLeadTimeSetUp", content);
        //    return await response.Content.ReadAsStringAsync();
        //}

        //public async Task<string> PostRMWiseLeadTime(List<TblRMLeadTimeSetUp> values)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var json = JsonConvert.SerializeObject(values);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    var response = await client.PostAsync(apiServiceUrl + "RMLeadTimeSetUp", content);
        //    return await response.Content.ReadAsStringAsync();
        //}
        public async Task<string> PostLeadTimeSetup(List<TblRMLeadTimeSetUp> values)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(values);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(apiServiceUrl + "RMLeadTimeSetUp", content);
            return await response.Content.ReadAsStringAsync();
        }     

        public async Task<TblRMLeadTimeSetUp> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmleadtime/" + id);
            var text = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TblRMLeadTimeSetUp>(text);
        }

        public async Task<List<TblRMLeadTimeSetUp>> GetLeadTimeSetupList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmleadtime/list?search=" + Uri.EscapeDataString(search));
            var text = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<TblRMLeadTimeSetUp>>(text);
        }

        public async Task<List<RMCategory>> GetRMCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmcategory");//GetList
            var text = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<RMCategory>>(text);
        }
        public async Task<string> GetCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmcategory/GetList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        //public async Task<List<ViewRItemShow>> GetRMListByCategory(int catid)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "rm/GetRitemByCatid" + catid.ToString());
        //    var text = await response.Content.ReadAsStringAsync();
        //    return JsonConvert.DeserializeObject<List<ViewRItemShow>>(text);
        //}

        public async Task<List<ViewRItemShow>> GetRMListByCategory(int catid)
        {
            // 1. Validate input  
            if (catid <= 0)
                throw new ArgumentException("Invalid category ID.", nameof(catid));

            var client = _httpClientFactory.CreateClient();
            // Ensure slash before catid  
            var requestUri = $"{apiServiceUrl.TrimEnd('/')}/rm/GetRitemByCatid/{catid}";

            try
            {
                // 2. Send request  
                var response = await client.GetAsync(requestUri);

                // 3. If not successful, log & return empty list or throw  
                if (!response.IsSuccessStatusCode)
                {
                    // You can log response.StatusCode here  
                    return new List<ViewRItemShow>();
                }

                // 4. Read and parse JSON  
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json))
                    return new List<ViewRItemShow>();

                try
                {
                    var items = JsonConvert.DeserializeObject<List<ViewRItemShow>>(json);
                    return items ?? new List<ViewRItemShow>();
                }
                catch (JsonException jex)
                {
                    // Log jex.Message if desired  
                    return new List<ViewRItemShow>();
                }
            }
            catch (HttpRequestException httpEx)
            {
                // Network or DNS failure  
                // Log httpEx.Message  
                return new List<ViewRItemShow>();
            }
            catch (Exception ex)
            {
                // Unexpected exception  
                // Log ex.Message  
                throw; // or return empty list, depending on your policy  
            }
        }
        //public async Task<List<ViewCategoryWiseLeadTimeSetUp>> GetCategoryWiseLeadTime()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "RMLeadTimeSetUp/GetCategoryWiseLeadTime");//GetList
        //    var text = await response.Content.ReadAsStringAsync();
        //    return JsonConvert.DeserializeObject<List<ViewCategoryWiseLeadTimeSetUp>>(text);
        //}
        public async Task<List<ViewCategoryWiseLeadTimeSetUp>> GetCategoryWiseLeadTime()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RMLeadTimeSetUp/GetCategoryWiseLeadTime");//GetList
            var text = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ViewCategoryWiseLeadTimeSetUp>>(text);
        }
        public async Task<List<ViewRMWiseLeadTimeSetUp>> GetRMWiseLeadTimeByCategory(long categoryId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RMLeadTimeSetUp/GetRMWiseLeadTimeByCategory/" + categoryId.ToString());
            var text = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ViewRMWiseLeadTimeSetUp>>(text);
        }

    }
}
