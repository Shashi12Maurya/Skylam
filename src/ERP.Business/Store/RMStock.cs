using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ERP.Business.Store
{
    public class RMStock : IRMStockContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public RMStock(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<List<ViewRMStock>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStock>>(content);
            return result;
        }

        public async Task<List<ViewRMStock>> Get(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStock>>(content);
            return result;
        }

        public async Task<string> GetRMCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/RMCategory");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetRMSubCategoryList(long catid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/RMSubCategory/" + catid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetRMList(int scatid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/GetRMList/" + scatid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewRMStock>> GetViewRMCurrentStock(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewRMCurrentStock", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStock>>(content);
            return result;
        }

        public async Task<List<ViewRMStockRackWise>> GetViewRMStockRackWise(long ritemid, int storeid, int branchid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock/GetViewRMStockRackWise/" + ritemid + "/" + storeid + "/" + branchid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStockRackWise>>(content);
            return result;
        }

        public async Task<List<RMMovement>> GetRMMovement(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "RMStock/GetRMMovement", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<RMMovement>>(content);
            return result;
        }

        public async Task<List<RMMovement>> RMMovementPrint()
        {
            var client = _httpClientFactory.CreateClient();
            RMSearch RMS = new RMSearch();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "RMStock/RMMovementPrint", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<RMMovement>>(content);
            return result;
        }

        public async Task<List<ViewRMLedger>> GetViewRMLedger(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewRMLedger", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMLedger>>(content);
            return result;
        }

        public async Task<double> GetViewRMLedgerOPOnDate(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewRMLedgerOPOnDate", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = Convert.ToDouble(content);
            return result;
        }



        public async Task<string> GetStoreList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RackMaster/GetStoreList/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRMList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/GetRMList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewRMStatus>> GetViewRMStatus(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewRMStatus", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStatus>>(content);
            Console.Write("Hello Status");
            return result;
        }

        public async Task<string> CalculateRMStatus()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock/CalculateRMStatus");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }


        public async Task<List<ViewWorkPlanBOMRuning>> GetViewWorkPlanBOMRuning(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewWorkPlanBOMRuning", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewWorkPlanBOMRuning>>(content);
            return result;
        }


        public async Task<List<ViewSaleOrderItemBalBOM>> GetViewSaleOrderItemBalBOM(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewSaleOrderItemBalBOM", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleOrderItemBalBOM>>(content);
            return result;
        }
        public async Task<string> GetBranchList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "branch/GetListBranch/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewRMStockRackWise>> GetViewRawMateriaStockRackWise(long ritemid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock/GetViewRawMaterialStockRack/" + ritemid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStockRackWise>>(content);
            return result;
        }
        public async Task<List<ViewRMDeadStock>> GetViewRMDeadStock(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetViewRMDeadStock", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMDeadStock>>(content);
            return result;
        }

        public async Task<List<ViewRMDeadStockBase>> GetViewRMDeadStockBase(long ritemid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rmstock/GetViewRMDeadStockBase/" + ritemid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMDeadStockBase>>(content);
            return result;
        }

        public async Task<List<ViewRMLedger>> GetRMStockDateList(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/GetRMStockDateList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMLedger>>(content);
            return result;
        }
        //public async Task<List<RMStockAsOnDate>> GetRMStockDateList(RMSearch RMS)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var myContent = JsonConvert.SerializeObject(RMS);
        //    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //    var byteContent = new ByteArrayContent(buffer);
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var response = await client.PostAsync(apiServiceUrl + "rmstock/GetRMStockDateList", byteContent);
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<RMStockAsOnDate>>(content);
        //    return result;
        //}
        public async Task<string> CalculateRMStockDateList(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rmstock/CalculateRMStockDateList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = content;
            return result;
        }

        public async Task<List<ViewRMStockRackWise>> GetViewRMStockRackWise(RMSearch RMS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(RMS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "RMStock/GetViewRMStockRackWise", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRMStockRackWise>>(content);
            return result;
        }

        public async Task<List<ViewRackWiseRM>> GetRackMasterList(RMSearch values)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(values);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "rackmaster/GetRackWiseRMCount", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewRackWiseRM>>(content);
            // Console.Write("Hello Status");
            return result;
        }
        public async Task<string> GetRackList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RackMaster/GetList/");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
