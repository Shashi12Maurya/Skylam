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
    public class ProductOpeningStock : IProductOpeningStockContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;

        public ProductOpeningStock(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
        }
        public async Task<string> GetProductList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "product/GetNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetProductCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "product/GetAllProductCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetStoreList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "StoreMaster/GetStoreList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRackList(long storeid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rackmaster/GetStoreRackList/" + storeid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ViewProductOpStockDetails>> GetProductOpStockDetails(long productid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productopeningstock/GetProductOpStockDetails/" + productid.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductOpStockDetails>>(content);
            return result;
        }
        public async Task<string> Post(ProductOpStockDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        //public async Task<string> PostGenerateProductQRCode(ProductOpStockDetails value)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var myContent = JsonConvert.SerializeObject(value);
        //    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //    var byteContent = new ByteArrayContent(buffer);
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var response = await client.PostAsync(apiServiceUrl + "productopeningstock/PostGenerateProductQRCode", byteContent);
        //    var content = response.Content.ReadAsStringAsync();
        //    return (content.Result);
        //}
        public async Task<string> PostGenerateProductQRCode(ReturnSheetsGenerateQRModel value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/PostGenerateProductQRCode", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> Put(ProductOpStockDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "productopeningstock", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }


        public async Task<ViewProductOpStockDetails> ProductBarcodeDetails(string ProductQRCode)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productopeningstock" + "?ProductQRCode=" + ProductQRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewProductOpStockDetails>(content);
            return result;
        }

        public async Task<string> PutProductMoveAwayByQR(ProductOpStockDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "productopeningstock/PutProductMoveAwayByQR", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        //public async Task<List<ViewProductOpStockDetails>> QRCodeDetails(string BatchNo, long rackid)
        //{
        //    var client = _httpClientFactory.CreateClient();

        //    var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetProductOPStockQRPrintBatchWise/" + rackid + "?BatchNo=" + BatchNo.ToString());
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewProductOpStockDetails>>(content);
        //    return result;
        //}

        public async Task<List<ViewProductOpStockDetails>> QRCodeDetails(string BatchNo, long rackid, long productid, string gradecode)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetProductOPStockQRPrintBatchWise/" + rackid + "/" + productid + "?BatchNo=" + BatchNo.ToString() + "&gradecode=" + gradecode.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductOpStockDetails>>(content);
            return result;
        }

        public async Task<string> Delete(string batchno, int userid, long productid, long rackid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "ProductOpeningStock/Delete/" + userid +"/" + productid  + "/" + rackid + "?batchno=" + batchno.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> DeleteQRCode(int id, int userid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "ProductOpeningStock/DeleteQRCode/" + id.ToString() + "/" + userid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<int> CheckQRCode(string QRCode)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/CheckQRCode/" + "?QRCode=" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<string> CheckRackNo(string RackQRCode)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/CheckRackNo/" + "?RackQRCode=" + RackQRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }

        public async Task<string> CheckProductCode(string ProductQRCode)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/CheckProductCode/" + "?ProductQRCode=" + ProductQRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return content;
        }

        public async Task<JsonForProductOpStockList> LoadData(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductOpStockList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductOpStockList>(content);
            return result;
        }
        public async Task<JsonForProductStockList> LoadProductStockData(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductStockList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductStockList>(content);
            return result;
        }
        //public async Task<JsonForProductStockList> LoadProductStockData(ProductOpStockSearch _osearch)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
        //    var myContent = JsonConvert.SerializeObject(_osearch);
        //    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        //    var byteContent = new ByteArrayContent(buffer);
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        //    var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductStockList", byteContent);
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<JsonForProductStockList>(content);
        //    return result;
        //}

        //public async Task<JsonForProductStockList> LoadProductStockData(ProductOpStockSearch _osearch)
        //{
        //    var client = _httpClientFactory.CreateClient();
        //    var myContent = JsonConvert.SerializeObject(_osearch);
        //    var byteContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(myContent));
        //    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        //    // Post request to the server
        //    var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductStockList", byteContent);
        //    // Ensure successful response status code
        //    response.EnsureSuccessStatusCode();
        //    // Read and deserialize the response content
        //    var content = await response.Content.ReadAsStringAsync();
        //    var result = JsonConvert.DeserializeObject<JsonForProductStockList>(content);
        //    return result;
        //}

        public async Task<string> GetUserList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "User/GetUser");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<List<ViewOpStockDetails>> Get()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "openingstock");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOpStockDetails>>(content);
            return result;
        }

        public async Task<OpeningStockDetails> Get(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "openingstock/" + id.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<OpeningStockDetails>(content);
            return result;
        }

        public async Task<List<ViewOpStockDetails>> GetViewOpStockDetails(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "openingstock/GetViewOpStockDetails/?search=" + search);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewOpStockDetails>>(content);
            return result;
        }

        public async Task<long> GetNewOpStockId()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "openingstock/GetNewOpStockId");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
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



        public async Task<string> GetSupplierList(long ritemid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "openingstock/GetSupplierList/" + ritemid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }






        //public async Task<List<ViewRackMaster>> GetRackMasterList(string search)
        //{
        //    var response = await client.GetAsync(apiServiceUrl + "rackmaster/GetRackMasterList/" + search);
        //    var content = await response.Content.ReadAsStringAsync();

        //    var result = JsonConvert.DeserializeObject<List<ViewRackMaster>>(content);
        //    return result;
        //}

        //public async Task<string> GetNewRackNo(int categoryId)
        //{
        //    var response = await client.GetAsync(apiServiceUrl + "rackmaster/GetNewRackNo/" + categoryId.ToString());
        //    var content = await response.Content.ReadAsStringAsync();
        //    return content;
        //}

        //public async Task<int> GetNewCategorySNo(long categoryId)
        //{
        //    var response = await client.GetAsync(apiServiceUrl + "rackmaster/GetNewCategorySNo/" + categoryId.ToString());
        //    var content = await response.Content.ReadAsStringAsync();
        //    return Convert.ToInt32(content);
        //}







        public async Task<int> GetIsBatchOfRM()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FormSetting/GetIsBatchOfRM");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }
        public async Task<string> GetRMList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "rm/GetRMList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> RMSuppRate(long rmid, long suppid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "RM/GetRMSupplier/" + rmid + "/" + suppid);
            var content = await response.Content.ReadAsStringAsync();

            return (content);
        }
        public async Task<string> UpdateOPStockRate(List<OpeningStockDetails> value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "openingstock/UpdateOPStockRate", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> MoveRack(List<ProductOpStockDetails> value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/UpdateRack", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> GetGradeCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Grade/GetGradeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> PutGradeChangeByQR(ProductOpStockDetails value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "productopeningstock/PutGradeChangeByQR", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> GetBrandList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Brand/GetBrand");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetFinishList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/FinishMetalList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<JsonForProductStockList> LoadMinMaxLevelData(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/MinMaxLevelReport", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductStockList>(content);
            return result;
        }

        public async Task<string> CheckProductQRCode(string QRCode)
        {
            var client = _httpClientFactory.CreateClient();

            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/CheckProductQRCode/" + "?QRCode=" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> DeleteProductByQR(ProductOpStockLog value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/DeleteProductByQR", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

        public async Task<string> GetProCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductCategory/GetProCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetAllProSubCategoryList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductSubCategory/GetAllProSubCategoryList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetProductStatusList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Product/GetProductStatusList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForProductMinLevelReport> LoadMinimumLevelData(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/MinimumLevelReport", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductMinLevelReport>(content);
            return result;
        }
        public async Task<string> GetThicknessList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Thickness/GetListThickness");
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

        public async Task<string> GetMasterFinishList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "FinishMetal/GetMasterFinishList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        //add archi
        public async Task<JsonForDeleteProductStockList> LoadProductStockQRData(ProductOpStockSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/DeleteProductQRList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForDeleteProductStockList>(content);
            return result;
        }
        public async Task<JsonForProductGradeChange> LoadProductGradeChangeData(ProductOpStockSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductGradeChangeList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductGradeChange>(content);
            return result;
        }
        public async Task<JsonForProductRackChange> LoadProductRackChangeData(ProductOpStockSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/ProductRackChangeList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductRackChange>(content);
            return result;
        }
        public async Task<ViewProductOpStockDetails> GetQRCodeList(string QRCode)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            //var response = await client.GetAsync($"{apiServiceUrl}ProductOpeningStock/GetQRCodeList?QRCode={Uri.EscapeDataString(QRCode)}");
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetQRCodeList/" + "?QRCode=" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ViewProductOpStockDetails>(content);
            return result;

        }
        public async Task<ViewDispatchDeatils> GetDispatchList(string QRCode)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            //var response = await client.GetAsync($"{apiServiceUrl}ProductOpeningStock/GetDispatchList?QRCode={Uri.EscapeDataString(QRCode)}");
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetDispatchList/" + "?QRCode=" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ViewDispatchDeatils>(content);
            return result;

        }
        public async Task<string> GetProductCodesByItemCode(string itemcode)
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "product/GetProductCodesByItemCode/" + itemcode.ToString());
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<string> GetQcScanVerified(string QRCode, int VerifiedBy)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetQcScanVerified/" + QRCode.ToString() + "/" + VerifiedBy.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetQcScanVerified(string QRCode, int VerifiedBy, long ErrorCodeId, string GradeCode)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetQcScanVerified/" + QRCode.ToString() + "/" + VerifiedBy.ToString() + "/" + ErrorCodeId.ToString() + "/" + GradeCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> ErrorCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ErrorCode/ErrorCodeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetSourceOfQRList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetSourceOfQRList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetBuyerList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetRefNoList(long BuyerId)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "SheetsReturn/GetRefNoList/" + BuyerId.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> PostQCVerify(ProductionQCVerifyMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/PostQCVerify", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> GetNewQCId()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "productopeningstock/GetNewQCId");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<JsonForProductionQCVerified> LoadQCVerifiedData(ProductOpStockSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/QCVerifiedList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionQCVerified>(content);
            return result;
        }

        public async Task<string> UpdateQCStatus(ProductionQCVerifyMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "ProductOpeningStock/UpdateQCStatus", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<string> GetRemarks()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "productopeningstock/GetRemarks");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<List<ViewProductionQCVerifyDetails>> QRListAfterQC(long QCVerifyId)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productopeningstock/QRListAfterQC/" + QCVerifyId);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewProductionQCVerifyDetails>>(content);
            return result;
        }
        public async Task<string> GetPressList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "PressMaster/GetPressList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetPRDReportTypeList()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "productionplan/GetPRDReportTypeList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<JsonForProductionReport> LoadProductionReport(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/GetProductionReport", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionReport>(content);
            return result;
        }
        public async Task<string> RemoveQR(ProductionQCVerifyChild value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/RemoveQR", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }
        public async Task<JsonForBalanaceQRForQC> LoadBalanceQRForQC(ProductOpStockSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "productopeningstock/GetBalanceQRForQC", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForBalanaceQRForQC>(content);
            return result;
        }
        public async Task<JsonForProductionQCItemWise> LoadQCItemWiseData(ProductOpStockSearch _obj)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_obj);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "ProductOpeningStock/GetQCItemWise", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForProductionQCItemWise>(content);
            return result;
        }
        public async Task<string> BuyerList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "Buyer/GetBuyerNameList");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<string> QCIdList()
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetQCIdList");
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }

        public async Task<string> UpdateQRStatus(string qrcode,int userid)
        {
            var client = _httpClientFactory.CreateClient();                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/UpdateQRStatus/"+ userid.ToString() + "?qrcode=" + qrcode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<List<ProductionQCVerifyMaster>> GetQCVerifyMasterDetails()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "productopeningstock/GetQCVerifyMasterDetails");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ProductionQCVerifyMaster>>(content);
            return result;
        }
        public async Task<string> GetQCDetails(long QCId)
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);

                var response = await client.GetAsync(apiServiceUrl + "productopeningstock/GetQCDetails/"+ QCId.ToString());
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {
            }
            return content;
        }
        public async Task<string> BackInStock(string QRCode)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "ProductOpeningStock/GetBackInStock/" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
