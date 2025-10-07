using ERP.Business.Contracts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.Domain.Entities;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

namespace ERP.Business
{
    public class EInvoice : IEInvoiceContract
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private IConfiguration Configuration { get; set; }
        string apiServiceUrl;
        string reportServiceUrl;
        string eInvoiceToken;

        public EInvoice(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            Configuration = configuration;
            this.apiServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
            this.reportServiceUrl = Configuration.GetValue<string>("WebApplicationSettings:ReportServiceUrl");
            this.eInvoiceToken = Configuration.GetValue<string>("WebApplicationSettings:EInvoiceToken");
        }

        public async Task<List<ViewForEInvoicePost>> GetInvoiceForGSTZEN(long invoiceid)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(apiServiceUrl + "EInvoice/GetInvoiceForGSTZEN/" + invoiceid);
            var content = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<List<ViewForEInvoicePost>>(content);
            return result;
        }

        public async Task<GSTZENResponse> PostInvoice(InvoiceModelForGSTZEN value)
        { var client = _httpClientFactory.CreateClient();
            
                //Trail Keys
                client.DefaultRequestHeaders.Add("Token", eInvoiceToken);

                var myContent = JsonConvert.SerializeObject(value);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync("https://my.gstzen.in/~gstzen/a/post-einvoice-data/einvoice-json/", byteContent);
                var content = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<GSTZENResponse>(content);
                return result;
                         
        }

        public async Task<string> PostGSTZENResponse(GSTZENResponse value)
        {
            var client = _httpClientFactory.CreateClient();
            var myContent = JsonConvert.SerializeObject(value);
            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            var byteContent = new ByteArrayContent(buffer);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var response = await client.PostAsync(apiServiceUrl + "EInvoice", byteContent);
            var content = response.Content.ReadAsStringAsync();
            return (content.Result);
        }

    }
}
