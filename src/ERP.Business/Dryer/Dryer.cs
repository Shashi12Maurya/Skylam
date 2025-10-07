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
    public class Dryer : IDryerContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Dryer(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetDryerTypeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DryerPlan/GetDryerType");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetItemCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetItemCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<TblDryerPlanMaster> GetDryerPlanNo(TblDryerPlanMaster _oTblDryerPlanMaster)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oTblDryerPlanMaster);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DryerPlan/GetDryerPlanNo", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<TblDryerPlanMaster>(content);
            return result;
        }
        public async Task<List<ViewOrderForDryerPlan>> DryerPlan(DryerSearch SO)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(SO);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DryerPlan/DryerPlan", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOrderForDryerPlan>>(content);
            return result;
        }
        public async Task<string> GetRCList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DryerPlan/GetRCList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<APIPostResponse> Post(TblDryerPlanMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "DryerPlan", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> GetUserList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "User/GetUser");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForDryerPlanMasterList> LoadDataDryerPlan(DryerSearch SO)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(SO);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DryerPlan/DryerPlanList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDryerPlanMasterList>(content);
            return result;
        }
        public async Task<string> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "DryerPlan/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewDryerPlanDetails>> DryerPlanDetailsList(long dryerPlanMasterId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DryerPlan/DryerPlanDetailsList/" + dryerPlanMasterId);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDryerPlanDetails>>(content);
            return result;
        }
    }
}
