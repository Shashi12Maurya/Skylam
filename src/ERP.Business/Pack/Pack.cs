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
    public class Pack : IPackContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Pack(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }

        public async Task<long> GetNewPackMasterId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetNewPackMasterId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<long> GetPackChildId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetPackChildId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content); ;
        }

        public async Task<APIPostResponse> Post(TblPackDetails value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PostAsync(apiServiceUrl + "Pack", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }

        public async Task<APIPostResponse> Put(TblPackDetails value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                var response = await client.PutAsync(apiServiceUrl + "Pack", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }

        
        public async Task<string> GetRitemDetails(long ritemid)
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(apiServiceUrl + "RM/GetRMDetails/" + ritemid.ToString());
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
		public async Task<int> Delete(int id)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.DeleteAsync(apiServiceUrl + "Pack/Delete/" + id.ToString());
			var content = await response.Content.ReadAsStringAsync();

			return Convert.ToInt16(content);
		}
		public async Task<List<TblPackDetails>> Get()
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync(apiServiceUrl + "Pack");
			var content = await response.Content.ReadAsStringAsync();

			var result = JsonConvert.DeserializeObject<List<TblPackDetails>>(content);
			return result;
		}
		public async Task<TblPackDetails> Get(int id)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync(apiServiceUrl + "Pack/" + id.ToString());
			var content = await response.Content.ReadAsStringAsync();

			var result = JsonConvert.DeserializeObject<TblPackDetails>(content);
			return result;
		}
        public async Task<string> GetPRDPackFinish()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetPRDPackFinish");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetRMForListPack()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetRMForListPack");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetListThickness()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Thickness/GetListThickness");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        
        public async Task<List<ViewPackMasterList>> GetPackList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetPackList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPackMasterList>>(content);
            return result;
        }
        public async Task<ViewPackDetails> Get(long id)
		{
			ViewPackDetails result = new ViewPackDetails();
			try
			{
				var client = _httpClientFactory.CreateClient();
				var response = await client.GetAsync(apiServiceUrl + "Pack/GetPack/" + id.ToString());
				var content = await response.Content.ReadAsStringAsync();
				result = JsonConvert.DeserializeObject<ViewPackDetails>(content);
			}
			catch (Exception)
			{

			}
			return result;
		}
		public async Task<List<ViewPackDetails>> GetPackChild(long id)
		{
			List<ViewPackDetails> result = new List<ViewPackDetails>();
			try
			{
				var client = _httpClientFactory.CreateClient();
				var response = await client.GetAsync(apiServiceUrl + "Pack/GetPackChild/" + id.ToString());
				var content = await response.Content.ReadAsStringAsync();
				result = JsonConvert.DeserializeObject<List<ViewPackDetails>>(content);
			}
			catch (Exception)
			{

			}
			return result;
		}
        //public async Task<List<ViewPackDetails>> GetPackDetailsList(int MFID, int THID)
        public async Task<List<ViewPackDetails>> GetPackDetailsList(int packmasterid)
        {
            var client = _httpClientFactory.CreateClient();
            //var response = await client.GetAsync(apiServiceUrl + "Pack/GetPackDetailsList/" + MFID.ToString() + "/" + THID);
            var response = await client.GetAsync(apiServiceUrl + "Pack/GetPackDetailsList/" + packmasterid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPackDetails>>(content);
            return result;
        }
		public async Task<int> CheckDuplicate(string search)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync(apiServiceUrl + "Pack/CheckDuplicate/?value=" + search.ToString());
			var content = await response.Content.ReadAsStringAsync();

			return Convert.ToInt16(content);
		}
		public async Task<string> GetTissueOrBarrierList()
		{
			var client = _httpClientFactory.CreateClient();
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
			var response = await client.GetAsync(apiServiceUrl + "productionplan/TissueOrBarrierList");
			var content = await response.Content.ReadAsStringAsync();
			return content;
		}
	}
}
