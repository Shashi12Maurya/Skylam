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
    public class Buyer : IBuyerContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public Buyer(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<List<BuyerDetails>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<BuyerDetails>>(content);
            return result;
        }

        public async Task<BuyerDetails> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<BuyerDetails>(content);
            return result;
        }
        public async Task<string> GetBuyerTypeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerTypeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetCountryList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetCountryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetStateList(int Countryid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetStateList/" + Countryid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetCityList(int Stateid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetCityList/" + Stateid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewBuyerDetails>> GetBuyerList(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerList/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBuyerDetails>>(content);
            return result;
        }
       
        public async Task<int> GetNewBuyerId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetNewBuyerId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<int> CheckDuplicate(string search)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/CheckDuplicate/?value=" + search.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<string> Post(BuyerDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "buyer", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> Put(BuyerDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "buyer", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<int> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.DeleteAsync(apiServiceUrl + "buyer/Delete/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<string> GetCurrencyList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "supplier/GetCurrencyList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ConsigneeDetails>> GetConsigneeName()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "consignee/GetConsigneeName");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ConsigneeDetails>>(content);
            return result;
        }

        public async Task<string> GetBankNameList()
        {


            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "bank/GetBankNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<int> GetNewBuyerConsigneeId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetNewBuyerConsigneeId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<List<BuyerConsigneeDetails>> GetBuyerConsignee(int buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerConsignee/" + buyerid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<BuyerConsigneeDetails>>(content);
            return result;
        }

        public async Task<List<ConsigneeDetails>> GetConsigneeList(int buyerid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "consignee/GetConsigneeList/" + buyerid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ConsigneeDetails>>(content);
            return result;
        }

        public async Task<List<ViewBuyerBank>> GetBuyerBank(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerBank/" + id);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ViewBuyerBank>>(content);
            return result;
        }

        public async Task<string> PostBuyerBank(BuyerBankDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "buyer/PostBuyerBank", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<int> GetNewBuyerBankId()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetNewBuyerBankId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<int> DeleteBuyerBank(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.DeleteAsync(apiServiceUrl + "buyer/DeleteBuyerBank/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<List<ViewBuyerDetails>> GetBuyerDetails(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerDetails/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBuyerDetails>>(content);
            return result;
        }

        public async Task<List<ViewBuyerConsignee>> BuyerConsigneePrint(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/BuyerConsigneePrint/" + id);
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<ViewBuyerConsignee>>(content);
            return result;
        }

        #region Buyer Instruction
        public async Task<string> GetBuyerList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> PostBuyerInstruction(BuyerInstruction value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "buyer/PostBuyerInstruction", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<List<ViewBuyerInstruction>> GetBuyerInstructionList(BuyerInstructionSearch BI)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(BI);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "Buyer/GetBuyerInstructionList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBuyerInstruction>>(content);
            return result;
        }

        public async Task<string> PutBuyerInstruction(BuyerInstruction value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "buyer/PutBuyerInstruction", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<BuyerInstruction> GetBuyerInstruction(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerInstruction/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<BuyerInstruction>(content);
            return result;
        }

        public async Task<string> DeleteBuyerInstruction(int id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.DeleteAsync(apiServiceUrl + "buyer/DeleteBuyerInstruction/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }

        public async Task<string> PutActiveStatus(long BuyerInstructionId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "buyer/PutActiveStatus/" + BuyerInstructionId.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> FOBCIFList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "ModeOfShipment/FillModeOfShipment");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<List<BranchDetails>> GetBranchDetailsList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Branch/GetBranchList/");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<BranchDetails>>(content);
            return result;
        }
        public async Task<List<BuyerBranch>> GetBuyerBranchDetails(long id)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Buyer/GetBuyerBranchDetails/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<BuyerBranch>>(content);
            return result;
        }
        #endregion


        public async Task<List<ViewBuyerApprovalDetails>> BuyerListForApproval()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Buyer/BuyerListForApproval");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewBuyerApprovalDetails>>(content);
            return result;
        }

        public async Task<string> SaveApprovedStatus(BuyerApprovalDetails value)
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
                var response = await client.PostAsync(apiServiceUrl + "Buyer/SaveApprovedStatus", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }

        public async Task<List<BuyerDetails>> GetBuyerListForMerging(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerListForMerging/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<BuyerDetails>>(content);
            return result;
        }

        //public async Task<string> MergeBuyer(long[] buyerids)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //    string searchkey = "?";
        //    for (int i = 0; i < buyerids.Length; i++)
        //    {
        //        searchkey += "buyerids=" + buyerids[i].ToString() + "&";
        //    }
        //    var url = apiServiceUrl + "Buyer/MergeBuyer/" + searchkey.ToString();
        //    var response = await client.GetAsync(url);
        //    //var response = await client.GetAsync(apiServiceUrl + "RiceCoding/Delete/" + searchkey.ToString());
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}

        public async Task<string> MergeBuyer(long BuyerFromId, long BuyerToId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var url = apiServiceUrl + "Buyer/MergeBuyer/" + BuyerFromId.ToString() +"/"+ BuyerToId.ToString();
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetSalesPersonList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Employee/GetEmployeesList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
