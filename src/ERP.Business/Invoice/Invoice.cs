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
    public class Invoice : IInvoiceContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        string reportServiceUrl;

        public Invoice(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            this.reportServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ReportServiceUrl");
        }


        public async Task<string> GetConsigneeNameList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "consignee/GetConsigneeNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<ConsigneeDetails> GetConsigneeRecord(long consigneeid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "consignee/" + consigneeid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ConsigneeDetails>(content);
            return result;
        }

        public async Task<ViewBuyerDetails> GetBuyerDetails(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerDetails/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewBuyerDetails>(content);
            return result;
        }

        public async Task<List<INV_ViewDispatchProductList>> GetRecordForInvoice(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Invoice/GetRecordForInvoice/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<INV_ViewDispatchProductList>>(content);
            return result;

        }

       
        public async Task<string> GetMonthList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Month/GetMonthList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetYearList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Year/GetYearList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetCurrencyList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Currency/GetCurrencyNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetSessionYearList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "SessionYear/GetSessionYearList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<CompanyDetails> GetCompanyDetails()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Company/");
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CompanyDetails>(content);
            return result;
        }

        public async Task<string> GetListBranch()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "branch/GetListBranch");

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<ViewBranchDetails> GetBranchDetails(long branchid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "branch/GetBranchDetails/" + branchid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<ViewBranchDetails>(content);
            return result;
        }

        public async Task<string> FillTax()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Tax/filltax");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<long> GetNewDomesticInvoiceSerial()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetNewDomesticSerial");
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt64(content);
        }

        public async Task<string> GetNewDomesticInvoiceNO()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetNewDomesticNo");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<APIPostResponse> DomesticPost(INV_DomesticInvoiceMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "invoice/DomesticPost", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }

        public async Task<APIPostResponse> DomesticPut(INV_DomesticInvoiceMaster value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PutAsync(apiServiceUrl + "invoice/DomesticPut", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<APIPostResponse>(content);
            return result;
        }
        public async Task<DataTableJsonModelForDomesticInvoice> LoadDomesticInvoiceData(InvoiceSearch IS)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(IS);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "invoice/GetDomesticInvoiceList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<DataTableJsonModelForDomesticInvoice>(content);
            return result;
        }
        public async Task<INV_ViewDomesticInvoiceList> GetViewDomesticInvoiceList(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetViewDomesticInvoiceList/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<INV_ViewDomesticInvoiceList>(content);
            return result;
        }
        public async Task<List<ViewDomesticInvoice>> GetViewDomesticInvoice(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetViewDomesticInvoice/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewDomesticInvoice>>(content);
            return result;
        }
        public async Task<List<ViewPackingForDomesticInvoice>> GetRecordPackinglistForDomesticInvoice(long invoiceid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetRecordPackinglistForDomesticInvoice/" + invoiceid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewPackingForDomesticInvoice>>(content);
            return result;
        }

        public async Task<string> DomesticInvoiceDelete(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync(apiServiceUrl + "invoice/DomesticInvoiceDelete/" + id);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetDomesticInvoiceNoList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "Invoice/GetDomesticInvoiceNoList");

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<int> CheckDublicateDomesticInvoiceNo(string search)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/CheckDublicateDomesticInvoiceNo/?value=" + search.ToString());
            var content = await response.Content.ReadAsStringAsync();

            return Convert.ToInt16(content);
        }

        public async Task<string> GetInvoicePaymentTermsList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "InvoicePaymentTerms/GetInvoicePaymentTermsForList");

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }
        public async Task<string> GetInvoiceDeliveryTermsList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "InvoiceDeliveryTerms/GetInvoiceDeliveryTermsForList");

            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        //28.11.24
        public async Task<string> GetBuyerCodeList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "buyer/GetBuyerNameList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<JsonForInvoiceDispatchList> LoadData(InvoiceSearch _osearch)
        {
            var client = _httpClientFactory.CreateClient();

            var myContent = JsonConvert.SerializeObject(_osearch);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "Invoice/PendingInvoiceDispatchList", byteContent);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<JsonForInvoiceDispatchList>(content);
            return result;
        }


        public async Task<INV_DomesticInvoiceMaster> GetBuyerCurrentDomesticInvoiceDetails(long id, long invoiceid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetBuyerCurrentDomesticInvoiceDetails/" + id + "/" + invoiceid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<INV_DomesticInvoiceMaster>(content);
            return result;
        }
        public async Task<int> CheckUserDomesticInvoiceNo(int UserInvoiceNo, DateTime invoicedate)
        {
            var date = invoicedate.ToString("yyyy-MM-dd");
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Invoice/CheckUserDomesticInvoiceNo/" + UserInvoiceNo + "/" + date);
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToInt16(content);
        }

        public async Task<double> GetTaxRate(int taxid)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Tax/GetTaxRate/" + taxid.ToString());
            var content = await response.Content.ReadAsStringAsync();
            return Convert.ToDouble(content);
        }

        public async Task<List<INV_ViewDispatchProductList>> GetMultiRecordForInvoice(long[] ids)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            string searchkey = "?";
            for (int i = 0; i < ids.Length; i++)
            {
                searchkey += "DispatchProductId=" + ids[i].ToString() + "&";
            }
            var response = await client.GetAsync(apiServiceUrl + "Invoice/GetMultiRecordForInvoice/" + searchkey.ToString());
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<INV_ViewDispatchProductList>>(content);
            return result;
        }

        public async Task<string> GetProductList()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetProductList");
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetInvoiceTotalBIllOFBuyer_Session(INV_DomesticInvoiceMaster _oINVD)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var myContent = JsonConvert.SerializeObject(_oINVD);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "Invoice/GetInvoiceTotalBIllOFBuyer_Session", byteContent);
            var content = await response.Content.ReadAsStringAsync();
            return content;
        }

        public async Task<string> GetProductDetails(long fitemid)
        {
            string content = "";
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
                var response = await client.GetAsync(apiServiceUrl + "Invoice/GetProductDetails/" + fitemid.ToString());
                content = await response.Content.ReadAsStringAsync();
            }
            catch (Exception)
            {

                throw;
            }
            return content;
        }

        public async Task<List<INV_DispatchInvoice>> GetDispatchInvoice(long id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "invoice/GetDispatchInvoice/" + id);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<INV_DispatchInvoice>>(content);
            return result;
        }
        public async Task<List<INV_ViewDomesticInvoicePendingList>> InvoiceListForApproval()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(apiServiceUrl + "Invoice/InvoiceListForApproval");
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<INV_ViewDomesticInvoicePendingList>>(content);
            return result;
        }
        public async Task<string> SaveApprovedStatus(INV_DomesticApproval value)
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
                var response = await client.PostAsync(apiServiceUrl + "Invoice/SaveApprovedStatus", byteContent);
                var content = response.Content.ReadAsStringAsync();
                result = content.Result;
            }
            catch (Exception)
            {
            }
            return (result);
        }
    }
}
