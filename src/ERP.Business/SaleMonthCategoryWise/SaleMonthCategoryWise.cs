using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Threading.Tasks;

namespace ERP.Business
{
    public class SaleMonthCategoryWise : ISaleMonthCategoryWiseContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public SaleMonthCategoryWise(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<JsonForSaleMonthWiseList> LoadData(SaleMonthWiseSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "SaleMonthCategoryWise/SaleMonthCategoryWiseList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForSaleMonthWiseList>(content);
            return result;
        }
       
        public async Task<string> GetProCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductCategory/GetProCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetMonthList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Month/GetMonthList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetYearList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Year/GetYearList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
		public async Task<string> GetProSubCategoryList(long pcategoryId)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync(apiServiceUrl + "ProductSubCategory/GetProSubCategoryList/" + pcategoryId.ToString());
			var content = await response.Content.ReadAsStringAsync();
			return content;
		}
		public async Task<List<ViewSaleMonthCategoryWise>> GetSaleMonthCategoryWiseList(SaleMonthWiseSearch IS)
		{
			var client = _httpClientFactory.CreateClient();
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
			var myContent = JsonConvert.SerializeObject(IS);
			var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
			var byteContent = new ByteArrayContent(buffer);
			byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

			var response = await client.PostAsync(apiServiceUrl + "SaleMonthCategoryWise/GetSaleMonthCategoryWiseList", byteContent);
			var content = await response.Content.ReadAsStringAsync();

			var result = JsonConvert.DeserializeObject<List<ViewSaleMonthCategoryWise>>(content);
			return result;
		}
		public async Task<List<ViewSaleMonthCategoryWise>> GetSaleMonthList(SaleMonthWiseSearch IS)
		{
			var client = _httpClientFactory.CreateClient();
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
			var myContent = JsonConvert.SerializeObject(IS);
			var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
			var byteContent = new ByteArrayContent(buffer);
			byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

			var response = await client.PostAsync(apiServiceUrl + "SaleMonthCategoryWise/GetSaleMonthList", byteContent);
			var content = await response.Content.ReadAsStringAsync();

			var result = JsonConvert.DeserializeObject<List<ViewSaleMonthCategoryWise>>(content);
			return result;
		}
	}
}
