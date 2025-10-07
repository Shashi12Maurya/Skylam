using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;


namespace ERP.Business
{
    public class UserDashBoard : IUserDashBoardContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public UserDashBoard(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<string> GetUserList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserRight/GetUserList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> Post(List<TblUserDashBoard> value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "UserDashBoard", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = content;
            return result;
        }
        public async Task<List<TblDashBoardPoint>> GetUserDashBoardList()
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetUserDashBoardList");
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<TblDashBoardPoint>>(content);
            return result;
        }
        public async Task<List<ViewUserDashBoard>> GetUserAssignedDashBoardList(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetUserAssignedDashBoardList/" + id);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ViewUserDashBoard>>(content);
            return result;
        }

        public async Task<string> RemoveUserAssignedDashBoard(List<TblUserDashBoard> value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            var response = await client.PostAsync(apiServiceUrl + "UserDashBoard/RemoveUserAssignedDashBoard", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            var result = content;
            return result;
        }
        public async Task<List<ViewDashBoardRMMinLevel>> GetDashBoardRMMinLevel()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardRMMinLevel");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDashBoardRMMinLevel>>(content);
            return result;
        }

        public async Task<List<ViewDashBoardDelayedOrder>> GetDashBoardDelayedOrder()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardDelayedOrder");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDashBoardDelayedOrder>>(content);
            return result;
        }
        public async Task<List<ViewOrderStatus>> GetDashBoardUpcomingOrder()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardUpcomingOrder");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOrderStatus>>(content);
            return result;
        }
        public async Task<List<ViewPOBalance>> GetDashBoardUpcomingPO()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardUpcomingPO");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPOBalance>>(content);
            return result;
        }
        public async Task<List<ViewDashBoardProcessDelay>> GetDashBoardForProcessDelay()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardForProcessDelay");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDashBoardProcessDelay>>(content);
            return result;
        }
        public async Task<List<ViewOrderConfirmationDaysForDash>> GetOrderConfirmationDaysForDashboard()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetOrderConfirmationDaysForDashboard");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOrderConfirmationDaysForDash>>(content);
            return result;
        }

        //Pragya
        public async Task<List<ViewPOBalance>> GetDashBoardPOBalance()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardPOBalance");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPOBalance>>(content);
            return result;
        }

        public async Task<List<ViewSaleOrderDetails>> SaleOrderDetailsForOrderStatus()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/SaleOrderDetailsForOrderStatus");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleOrderDetails>>(content);
            return result;
        }

        //public async Task<List<ViewProductionJobworkDetails>> JobworkForOrderStatus()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/JobworkForOrderStatus");
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewProductionJobworkDetails>>(content);
        //    return result;
        //}

        public async Task<List<ViewTodayDispatchSummary>> GetDashBoardTodayDispatchSummary()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardTodayDispatchSummary");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewTodayDispatchSummary>>(content);
            return result;
        }

        public async Task<List<ViewProductStock>> GetDashBoardMinMaxLevelReport()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetDashBoardMinMaxLevelReport");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStock>>(content);
            return result;
        }

        public async Task<List<ViewProductStockMasterFinishWise>> GetViewProductStockMasterFinishWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewProductStockMasterFinishWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStockMasterFinishWise>>(content);
            return result;
        }
        public async Task<List<ViewProductStockThicknessWise>> GetViewProductStockThicknessWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewProductStockThicknessWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStockThicknessWise>>(content);
            return result;
        }

        public async Task<List<ViewProductStockCatWise>> GetViewProductStockCatWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewProductStockCatWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStockCatWise>>(content);
            return result;
        }

        public async Task<List<ViewScanTrend>> GetViewScanTrend()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewScanTrend");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewScanTrend>>(content);
            return result;
        }


        public async Task<List<ViewOngoingPacking>> GetViewOngoingPacking()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewOngoingPacking");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOngoingPacking>>(content);
            return result;
        }
        public async Task<List<ViewSaleMonthWise>> GetViewSaleMonthWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewSaleMonthWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleMonthWise>>(content);
            return result;
        }

        public async Task<List<ViewSaleTrend>> GetViewSaleTrend()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewSaleTrend");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleTrend>>(content);
            return result;
        }
    }
}
