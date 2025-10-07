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
    public class SuperAdminDashBoard : ISuperAdminDashBoardContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public SuperAdminDashBoard(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<SaleOrderDashboardModel> GetSalesDashboard()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetSalesDashboard");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<SaleOrderDashboardModel>(content);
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
        public async Task<List<ViewSaleMonthWise>> GetViewSaleMonthWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewSaleMonthWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewSaleMonthWise>>(content);
            return result;
        }

        public async Task<List<ViewBalanceOrderWithSumQty>> GetUpdatedOrderList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetUpdatedOrderList");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBalanceOrderWithSumQty>>(content);
            return result;
        }
        public async Task<ProductionDashboardModel> GetProductionDashboard()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetProductionDashboard");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ProductionDashboardModel>(content);
            return result;
        }
        public async Task<List<ProductionDashboard_QCTrendModel>> GetViewQCTrend()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetViewQCTrend");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ProductionDashboard_QCTrendModel>>(content);
            return result;
        }
        public async Task<FinishGoodsDashboardModel> GetFGInventoryDashboard()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetFGInventoryDashboard");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<FinishGoodsDashboardModel>(content);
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
        public async Task<List<ViewProductStockMasterFinishWise>> GetViewProductStockMasterFinishWise()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "UserDashBoard/GetViewProductStockMasterFinishWise");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStockMasterFinishWise>>(content);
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
        public async Task<RMStockSummaryModel> GetRMInventoryDashboard()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetRMInventoryDashboard");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<RMStockSummaryModel>(content);
            return result;
        }

        public async Task<List<RMStockConsumptionSummary>> GetRMMinimumLevelReport(int consumptionDays )
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{apiServiceUrl}SuperAdminDashBoard/GetRMMinimumLevelReport?consumptionDays={consumptionDays}";

            try
            {
                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<RMStockConsumptionSummary>>(content);
                return result ?? new List<RMStockConsumptionSummary>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
            }
        }
        //public async Task<List<RMStockConsumptionSummary>> GetRMMinimumLevelReport()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetRMMinimumLevelReport");
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<RMStockConsumptionSummary>>(content);
        //    return result;
        //}
        //public async Task<List<RMStockConsumptionSummary>> GetRMMinimumLevelReport()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var requestUrl = apiServiceUrl + "SuperAdminDashBoard/GetRMMinimumLevelReport";

        //    try
        //    {
        //        var response = await client.GetAsync(requestUrl);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            // You can throw a custom exception or log the failure here
        //            throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
        //        }

        //        var content = await response.Content.ReadAsStringAsync();

        //        var result = JsonConvert.DeserializeObject<List<RMStockConsumptionSummary>>(content);

        //        return result ?? new List<RMStockConsumptionSummary>(); // Fallback to empty list if deserialization returns null
        //    }
        //    catch (Exception ex)
        //    {
        //        // Optionally log the exception
        //        // _logger.LogError(ex, "Error fetching RM minimum level report");

        //        throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
        //    }
        //}
        public async Task<List<CategoryWiseQCSummaryForPRDDashBoard>> GetPRDCatWiseReport()
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = apiServiceUrl + "SuperAdminDashBoard/GetPRDCatWiseReport";

            try
            {
                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    // You can throw a custom exception or log the failure here
                    throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<List<CategoryWiseQCSummaryForPRDDashBoard>>(content);

                return result ?? new List<CategoryWiseQCSummaryForPRDDashBoard>(); // Fallback to empty list if deserialization returns null
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                // _logger.LogError(ex, "Error fetching RM minimum level report");

                throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
            }
        }
        //public async Task<List<BelowAvgDispatchReportModel>> GetBelowAvgDispatchReport()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var requestUrl = apiServiceUrl + "SuperAdminDashBoard/GetBelowAvgDispatchReport";

        //    try
        //    {
        //        var response = await client.GetAsync(requestUrl);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            // You can throw a custom exception or log the failure here
        //            throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
        //        }

        //        var content = await response.Content.ReadAsStringAsync();

        //        var result = JsonConvert.DeserializeObject<List<BelowAvgDispatchReportModel>>(content);

        //        return result ?? new List<BelowAvgDispatchReportModel>(); // Fallback to empty list if deserialization returns null
        //    }
        //    catch (Exception ex)
        //    {
        //        // Optionally log the exception
        //        // _logger.LogError(ex, "Error fetching RM minimum level report");

        //        throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
        //    }
        //}

        public async Task<List<BelowAvgDispatchReportModel>> GetBelowAvgDispatchReport(int dispatchDays, int stockDays)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{apiServiceUrl}SuperAdminDashBoard/GetBelowAvgDispatchReport?dispatchDays={dispatchDays}&stockDays={stockDays}";

            try
            {
                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<BelowAvgDispatchReportModel>>(content);
                return result ?? new List<BelowAvgDispatchReportModel>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
            }
        }
        public async Task<List<ViewProductStockCatWise>> GetViewProductStockChart()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetProductCateStockWiseReport");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductStockCatWise>>(content);
            return result;
        }

        public async Task<List<CategoryWiseQCSummaryForPRDDashBoard>> GetViewCatWiseChart()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SuperAdminDashBoard/GetViewCatWiseChart");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<CategoryWiseQCSummaryForPRDDashBoard>>(content);
            return result;
        }
        public async Task<List<ViewProductStockCatWise>> GetProductCateStockWiseReport()
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = apiServiceUrl + "SuperAdminDashBoard/GetProductCateStockWiseReport";

            try
            {
                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    // You can throw a custom exception or log the failure here
                    throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<List<ViewProductStockCatWise>>(content);

                return result ?? new List<ViewProductStockCatWise>(); // Fallback to empty list if deserialization returns null
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
            }
        }

        public async Task<List<ViewRMReorderLevelReport>> GetRMMinimumLevelManualReport_Partial()
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{apiServiceUrl}SuperAdminDashBoard/GetRMReorderLevelReport";

            try
            {
                var response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API call failed with status code: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<List<ViewRMReorderLevelReport>>(content);
                return result ?? new List<ViewRMReorderLevelReport>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve RM minimum level report.", ex);
            }
        }
    }
}
