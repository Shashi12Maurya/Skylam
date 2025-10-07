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
    public class PI : IPIContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        string reportServiceUrl;

        public PI(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            this.reportServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ReportServiceUrl");
        }

        public async Task<List<PIMaster>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<PIMaster>>(content);
            return result;
        }

        public async Task<ViewPI> Get(long pimasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/" + pimasterid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewPI>(content);
            return result;
        }

        public async Task<List<ViewPI>> Get(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/Get/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPI>>(content);
            return result;
        }

        public async Task<List<ViewPIChild>> GetChild(long pimasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetChild/" + pimasterid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPIChild>>(content);
            return result;
        }

        public async Task<long> GetNewPIMasterID()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetNewid");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content);
        }

        public async Task<long> GetNewPIChildID()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetNewChildid");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<long> GetNewPISerial()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetNewSerial");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content);
        }

        public async Task<string> GetNewPINO()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetNewNo");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }


        public async Task<string> GetConsigneeNameList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "consignee/GetConsigneeNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> FOBCIFList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ModeOfShipment/FillModeOfShipment");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetBuyerCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetOrderNoListForPI(long buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "saleorder/GetOrderNoListForPI/" + buyerid);    //workplan
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetSingleOrderNo(long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "saleorder/GetSingleOrderNo/" + orderid);    //workplan
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }


        public async Task<ViewBuyerDetails> GetBuyerDetails(long buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerDetails/" + buyerid);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ViewBuyerDetails>(content);
            return result;

        }

        public async Task<ConsigneeDetails> GetConsigneeRecord(long consigneeid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "consignee/" + consigneeid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ConsigneeDetails>(content);
            return result;
        }

        public async Task<List<ViewSaleOrderDetailsForPI>> GetOrderItems(long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "saleorder/GetOrderItemsPI/" + orderid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleOrderDetailsForPI>>(content);
            return result;
        }

        public async Task<string> Post(PIMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "pi", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> Put(PIMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "pi", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> Cancel(long pimasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/Cancel/" + pimasterid);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> Delete(long pimasterid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "pi/Delete/" + pimasterid);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewPIPrint>> GetPIPrint(long piid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "pi/GetPIPrint/" + piid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPIPrint>>(content);
            return result;
        }
        public async Task<List<ViewPI>> Get(PackingSearch PS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(PS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "pi/Get", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPI>>(content);
            return result;
        }
        public async Task<JsonForPI> LoadPI(PISearch _obj)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "pi/GetPI", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPI>(content);
            return result;
        }
        public async Task<JsonForPIReport> LoadPIReport(PISearch _obj)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "pi/GetPIReport", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForPIReport>(content);
            return result;
        }

    }
}
