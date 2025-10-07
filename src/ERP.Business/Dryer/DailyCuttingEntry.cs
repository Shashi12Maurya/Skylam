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
    public class DailyCuttingEntry : IDailyCuttingEntryContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public DailyCuttingEntry(IConfiguration configuration, IHttpClientFactory httpClientFactory)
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
        public async Task<string> GetShiftList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "shift/ShiftList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<TblDailyCuttingEntryMaster> GetCuttingEntryNo(TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster)
       
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oTblDailyCuttingEntryMaster);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DailyCuttingEntry/GetCuttingEntryNo", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<TblDailyCuttingEntryMaster>(content);
            return result;
        }
       
        public async Task<string> GetCuttingPlanNO()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "KraftPaperCuttingPlan/GetKraftPaperCuttingPlanList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetCuttingPlanNOList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "KraftPaperCuttingPlan/GetKraftPaperCuttingPlanNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<long> GetNewDailyPlanMasterId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/GetNewDailyPlanMasterId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<long> GetNewDailyPlanChildId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/GetNewDailyPlanChildId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }
        public async Task<APIPostResponse> Post(TblDailyCuttingEntryMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "DailyCuttingEntry", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }
        //public async Task<List<ViewDailyCuttingEntryDetails>> DailyEntryDetailsList(long dailyCuttingEntryMasterId)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/DailyEntryDetailsList/" + dailyCuttingEntryMasterId);
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewDailyCuttingEntryDetails>>(content);
        //    return result;
        //}


        public async Task<JsonForDailyCuttingPlanMasterList> LoadData(DryerSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DailyCuttingEntry/DailyCuttingEntryMasterList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDailyCuttingPlanMasterList>(content);
            return result;
        }
        public async Task<string> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "DailyCuttingEntry/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewKraftPaperCuttingChild>> KraftPaperCuttingPlanDetails(long KraftPaperCuttingPlanMasterId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/GetKraftPaperCuttingChild/" + KraftPaperCuttingPlanMasterId);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewKraftPaperCuttingChild>>(content);
            return result;
        }
        public async Task<List<ViewDailyCuttingPlanList>> CuttingPlanDetailsList(long dailyCuttingEntryMasterId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/DailyEntryDetailsList/" + dailyCuttingEntryMasterId);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDailyCuttingPlanList>>(content);
            return result;
        }
        public async Task<JsonForDailyCuttingDetailsList> LoadDataDetails(DryerSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "DailyCuttingEntry/DailyCuttingEntryDetailsList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDailyCuttingDetailsList>(content);
            return result;
        }

        public async Task<string> GetKraftPaperList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RM/FillRMKraftPaper");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<int> CheckRoleBatchNo(string roleBatchNo)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "DailyCuttingEntry/CheckRoleBatchNo/?value=" + roleBatchNo.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }
    }
}
