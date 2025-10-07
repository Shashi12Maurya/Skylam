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
    public class ProductionPlan : IProductionPlanContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        string reportServiceUrl;
        public ProductionPlan(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetPressList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "PressMaster/GetPressList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<long> GetNewLoadNo()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetNewLoadNo/");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return Convert.ToInt64(content);
        }
        public async Task<long> GetNewPRDID()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetNewPRDID");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return Convert.ToInt64(content);
        }
        public async Task<string> GetDayLiteList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "DayLite/GetListDayLite");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetProductList(long subcategoryid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "product/GetProductList/" + subcategoryid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetMasterFinishList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/GetMasterFinishList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //public async Task<string> GetThicknessList()
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //    var response = await client.GetAsync(apiServiceUrl + "Thickness/GetListThickness");
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}
        //public async Task<string> GetMasterFinishList(long productid)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //    var response = await client.GetAsync(apiServiceUrl + "FinishMetal/ProductFinishMetalList/" + productid.ToString());
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}
        public async Task<string> GetThicknessList(long productid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Thickness/GetProductThicknessList/" + productid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        //public async Task<APIPostResponse> Post(ProductionPlanMaster value)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //    var myContent = JsonConvert.SerializeObject(value);
        //    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //    var byteContent = new ByteArrayContent(buffer);
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var response = await client.PostAsync(apiServiceUrl + "productionplan", byteContent);
        //    var content = await response.Content.ReadAsStringAsync();
        //    var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
        //    return result;
        //}

        public async Task<APIPostResponse> Post(ProductionPlanMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(apiServiceUrl + "productionplan", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
                //result = content.Result;
            }
            catch (Exception)
            {
            }
            return result;
        }

        //public async Task<List<ViewBalanceOrderForProduction>> GetBalanceOrderForProduction(ProductionPlanSearch _osearch)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var myContent = JsonConvert.SerializeObject(_osearch);
        //    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //    var byteContent = new ByteArrayContent(buffer);
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        //    var response = await client.PostAsync(apiServiceUrl + "productionplan/GetBalanceOrderForProduction/", byteContent);
        //    var content = await response.Content.ReadAsStringAsync();
        //    var result = JsonConvert.DeserializeObject<List<ViewBalanceOrderForProduction>>(content);
        //    return result;
        //}
        public async Task<List<ViewProductionPlanDetails>> GetDayLitePlan(int sideid, int pressid)
        {
            List<ViewProductionPlanDetails> result = new List<ViewProductionPlanDetails>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetDayLitePlan/" + sideid.ToString()+"/"+ pressid.ToString());
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<ViewProductionPlanDetails>>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }
        public async Task<List<TblDayLite>> GetDayLiteDetails()
        {
            List<TblDayLite> result = new List<TblDayLite>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetDayLiteDetails");
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<TblDayLite>>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }
        //public async Task<List<ViewBalanceOrderWithScanQty>> GetBalanceOrderForProduction(string search)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "productionplan/GetBalanceOrderForProduction/?search=" + search);
        //    var content = await response.Content.ReadAsStringAsync();
        //    var result = JsonConvert.DeserializeObject<List<ViewBalanceOrderWithScanQty>>(content);
        //    return result;
        //}

        public async Task<string> GetProductionSideList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetProductionSideList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForProductionPlanMasterList> LoadProductionPlanMasterData(ProductionPlanSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productionplan/GetProductionPlanMasterList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionPlanMasterList>(content);
            return result;
        }
        public async Task<ViewProductionPlanMaster> GetProductionPlanMasterDetails(long productionplanid)
        {
            ViewProductionPlanMaster result = new ViewProductionPlanMaster();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetProductionPlanMasterDetails/" + productionplanid.ToString());
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<ViewProductionPlanMaster>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }
        public async Task<List<ViewProductionPlanDetails>> GetProductionPlanDetails(long productionplanid)
        {
            List<ViewProductionPlanDetails> result = new List<ViewProductionPlanDetails>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetProductionPlanDetails/" + productionplanid.ToString());
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<ViewProductionPlanDetails>>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }

        public async Task<APIPostResponse> Put(ProductionPlanMaster value)
        {
            APIPostResponse result = new APIPostResponse();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PutAsync(apiServiceUrl + "productionplan", byteContent);
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> Delete(long id,int userid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "productionplan/Delete/" + id.ToString()+"/"+ userid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetOrderListForPrdPlan()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "SaleOrder/GetOrderListForPrdPlan");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> FillProduct(long orderid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "product/FillProduct/" + orderid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewProductionPlanPackDetails>> ViewPrdPackDetails(long productionPlanId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productionplan/ViewPrdPackDetails/" + productionPlanId);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductionPlanPackDetails>>(content);
            return result;
        }

        public async Task<string> PostPrdPlanPackDetails(List<ProductionPlanPack> value)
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

                var response = await client.PostAsync(apiServiceUrl + "productionplan/PostPrdPlanPackDetails", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> GetShiftList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "shift/ShiftList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetTissueOrBarrierList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/TissueOrBarrierList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRangeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/RangeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRCList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/RCList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetErrorCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "ErrorCode/ErrorCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        //public async Task<List<ViewBalanceOrderForProduction>> GetOrderSearch(int FinishId, int OrderId, int ProductId, int ThicknessId, int MasterFinishId)
        //{
        //    List<ViewBalanceOrderForProduction> result = new List<ViewBalanceOrderForProduction>();
        //    try
        //    {
        //        var client = _httpClientFactory.CreateClient();
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //        var response = await client.GetAsync(apiServiceUrl + "productionplan/GetOrderSearch/" + FinishId.ToString() +"/"+ OrderId.ToString()+"/"+ ProductId.ToString()+"/"+ ThicknessId.ToString()+"/"+ MasterFinishId.ToString());
        //        var content = await response.Content.ReadAsStringAsync();
        //        result = JsonConvert.DeserializeObject<List<ViewBalanceOrderForProduction>>(content);
        //    }
        //    catch (Exception)
        //    {

        //    }
        //    return result;
        //}

        public async Task<JsonForProductionOrderSearch> GetOrderSearch(ProductionPlanSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productionplan/GetOrderSearch", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionOrderSearch>(content);
            return result;
        }

        public async Task<string> GetMasterFinish()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/GetMasterFinish");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPRDIdList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetPRDIdList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> PostProductionQC(List<ProductionPlanQC> value)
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

                var response = await client.PostAsync(apiServiceUrl + "productionplan/PostProductionQC", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
        public async Task<string> GetThicknessList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Thickness/GetListThickness");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> UpdatePrdStatus(long productionid, int userid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productionplan/UpdatePrdStatus/" + productionid.ToString()+"/"+ userid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //public async Task<string> GetLoadNo(long pressid, long sideid)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var response = await client.GetAsync(apiServiceUrl + "productionplan/GetNewLoadNo/" + pressid.ToString() + "/" + sideid.ToString());
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}
        public async Task<string> GetLoadNo(long pressid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetNewLoadNo/" + pressid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> DeleteProductionChild(long prdchildid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "productionplan/DeleteProductionChild/" + prdchildid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewProductionPlanDetails>> GetDayLitePlanForEdit(long sideid, long pressid, long PRDId)
        {
            List<ViewProductionPlanDetails> result = new List<ViewProductionPlanDetails>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetDayLitePlanForEdit/" + sideid.ToString() + "/" + pressid.ToString()+"/"+ PRDId.ToString());
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<ViewProductionPlanDetails>>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }
        public async Task<List<ViewProductionPlanDetails>> GetRunningDayLite(int pressid)
        {
            List<ViewProductionPlanDetails> result = new List<ViewProductionPlanDetails>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetRunningDayLite/" + pressid.ToString());
                var content = await response.Content.ReadAsStringAsync();
                result = JsonConvert.DeserializeObject<List<ViewProductionPlanDetails>>(content);
            }
            catch (Exception)
            {

            }
            return result;
        }

        public async Task<JsonForQuartineStockList> LoadQuartineStockList(ProductionPlanSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productionplan/QuartineStockList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForQuartineStockList>(content);
            return result;
        }
        public async Task<string> GetProductByMFinish(long mfid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetProductByMFinish/" + mfid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //public async Task<APIPostResponse> UpdatePRDPlanChild(ProductionPlanChild value)
        //{
        //    APIPostResponse result = new APIPostResponse();
        //    try
        //    {
        //        var client = _httpClientFactory.CreateClient();
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //        var myContent = JsonConvert.SerializeObject(value);
        //        var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //        var byteContent = new ByteArrayContent(buffer);
        //        byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //        var response = await client.PutAsync(apiServiceUrl + "productionplan/UpdatePRDPlanChild", byteContent);
        //        var content = await response.Content.ReadAsStringAsync();
        //        result = JsonConvert.DeserializeObject<APIPostResponse>(content);
        //        //result = content.Result;
        //    }
        //    catch (Exception)
        //    {
        //    }
        //    return result;
        //}
        public async Task<string> UpdatePRDPlanChild(ProductionPlanChild value)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "productionplan/UpdatePRDPlanChild", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> UpdateRemarks(long PRDPlanId, string remarks)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/UpdateRemarks/" + PRDPlanId.ToString() + "?remarks="+ remarks);
            var content = await response.Content.ReadAsStringAsync();

            return (content);
        }
        public async Task<string> GetPRDReportTypeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetPRDReportTypeList");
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
        public async Task<string> GetProductCodesByItemCode(string itemcode)
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "productionplan/GetProductCodesByItemCode/" + itemcode.ToString());
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }

        public async Task<string> MoveToNextLoad()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productionplan/MoveToNextLoad");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }


        public async Task<JsonForProductionPlanArticleWiseList> LoadProductionPlanArticleWiseData(ProductionPlanSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productionplan/GetProductionPlanArticleWiseList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionPlanArticleWiseList>(content);
            return result;
        }
        public async Task<string> GetOrderNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SaleOrder/GetOrderNoList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetBuyerCodeList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerNameList");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }

    }
}
