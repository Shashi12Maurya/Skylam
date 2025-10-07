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
    public class SPLHPRDPlan : ISPLHPRDPlanContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public SPLHPRDPlan(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetProductList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
      
        public async Task<string> GetPressList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "PressMaster/GetPressList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<SPLH_PRDPlanMaster> GetPlanNo_Session(SPLH_PRDPlanMaster _oSPLH_PRDPlanMaster)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oSPLH_PRDPlanMaster);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "SPLHPRDPlan/GetNewPlanNo", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<SPLH_PRDPlanMaster>(content);
            return result;
        }

        public async Task<long> GetNewPlanMasterID()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "SPLHPRDPlan/NewPlanMasterID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<long> GetPlanChildID()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "SPLHPRDPlan/NewPlanChildID");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<string> Post(SPLH_PRDPlanMaster value)
        {
            string result = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "SPLHPRDPlan", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> Put(SPLH_PRDPlanMaster value)
        {
            string result = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PutAsync(apiServiceUrl + "SPLHPRDPlan", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }

        public async Task<JsonForPRDPlan> LoadPRDPlanList(ScrapProcessSearch SP)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(SP);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "SPLHPRDPlan/SPLHPRDPlanList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPRDPlan>(content);
            return result;
        }
        public async Task<string> Delete(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "SPLHPRDPlan/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }
        public async Task<ViewProductForList> GetRMDetails(long ProductId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "product/ViewProduct/" + ProductId.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewProductForList>(content);
            return result;
        }

      
        public async Task<List<ViewSPLH_PRDPlanDetailsList>> GetSPLHPRDPlan(long id)
        {
            List<ViewSPLH_PRDPlanDetailsList> result = new List<ViewSPLH_PRDPlanDetailsList>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "SPLHPRDPlan/GetSPLHPRDPlan/" + id);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<ViewSPLH_PRDPlanDetailsList>>(content);
            }
            catch (Exception)
            {
            }
            return result;
        }

        public async Task<string> UpdatePrdStatus(long prdPlanId, int userid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SPLHPRDPlan/UpdatePrdStatus/" + prdPlanId.ToString() + "/" + userid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
