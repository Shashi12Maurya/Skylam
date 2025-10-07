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
    public class CarpenterDashBoard : ICarpenterDashBoardContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string CarpenterCardEndPoint;
        string CarpenterListEndPoint;

        public CarpenterDashBoard(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.CarpenterCardEndPoint = Configuration.GetValue<string>("WebApplicationSettings:CarpenterCardEndPoint");
            this.CarpenterListEndPoint = Configuration.GetValue<string>("WebApplicationSettings:CarpenterListEndPoint");
        }
        public async Task<CarpenterDashBoardModel> GetCarpenterDashboard()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                //var response = await client.GetAsync("https://app.skydecor.in/erpApi/api/totalCarpenter");
                var response = await client.GetAsync(CarpenterCardEndPoint);
                if (!response.IsSuccessStatusCode)
                {                    
                    return null;// Optionally log: response.StatusCode
                }
                var content = await response.Content.ReadAsStringAsync();
                var dashboardData = JsonConvert.DeserializeObject<ApiResponseModel>(content);// Deserialize directly to the model
                return dashboardData.Data;
            }
            catch (Exception ex)
            {                
                return null;// Optionally log ex.Message or ex.ToString()
            }
        }
        public async Task<List<CarpenterListModel>> LoadCarpenterData(CarpenterSearch search)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var jsonContent = JsonConvert.SerializeObject(search);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                //var response = await client.PostAsync("https://app.skydecor.in/erpApi/api/carpenterList", content);
                var response = await client.PostAsync(CarpenterListEndPoint, content);

                if (!response.IsSuccessStatusCode)
                {
                    // Log or throw an error based on the HTTP status
                    throw new HttpRequestException($"Failed to fetch data. StatusCode: {response.StatusCode}");
                }

                var responseString = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonConvert.DeserializeObject<CarpenterApiResponse>(responseString);
                return apiResponse?.Result ?? new List<CarpenterListModel>();
            }
            catch (Exception ex)
            {
                // Optionally log the error or rethrow
                Console.WriteLine($"Error fetching carpenter data: {ex.Message}");
                return new List<CarpenterListModel>();
            }
        }       
    }
}
