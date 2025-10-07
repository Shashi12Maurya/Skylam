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
    public class BatchEntry : IBatchEntryContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public BatchEntry(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<string> GetCompositionList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "CompositionType/GetCompositionTypeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetShiftList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetShiftList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetSupervisorList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetSupervisorList");
            //var response = await client.GetAsync(apiServiceUrl + "Worker/GetWProfileList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetHelperList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetHelperList");
            //var response = await client.GetAsync(apiServiceUrl + "Worker/GetWorkerNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<CH_ViewBatchComposition>> GetBatchCompositionDetails(int compositiontypeid)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetBatchCompositionDetails/" + compositiontypeid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<CH_ViewBatchComposition>>(content);
            return result;
        }
        public async Task<string> GetNewBatchNo()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "BatchEntry/BatchNo");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return (content);
        }
        public async Task<APIPostResponse> Post(CH_BatchMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "BatchEntry", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<string> GetBatchNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetBatchNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<JsonForBatchMasterList> LoadMasterData(CH_BatchEntrySearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "BatchEntry/BatchEntryMasterList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForBatchMasterList>(content);
            return result;
        }
        public async Task<List<CH_ViewBatchDetails>> GetBatchDetails(int batchmasterid)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetBatchDetails/" + batchmasterid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<CH_ViewBatchDetails>>(content);
            return result;
        }
        public async Task<string> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "BatchEntry/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<long> GetNewBatchLotNo()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "BatchEntry/GetNewBatchLotNo");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return Convert.ToInt64(content);
        }
        public async Task<List<CH_DailyProductionReport>> GetDailyConsumptionReport()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "BatchProduction/GetDailyConsumptionReport");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<CH_DailyProductionReport>>(content);
            return result;
        }
        public async Task<string> GetPressList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "PressMaster/GetPressList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
