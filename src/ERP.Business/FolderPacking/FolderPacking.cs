using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

public class FolderPacking : IFolderPackingContract
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly string _apiServiceUrl;

    public FolderPacking(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _apiServiceUrl = _configuration.GetValue<string>("WebApplicationSettings:ApiServiceUrl");
    }

    public async Task<string> GetNextCartonNoAsync()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"{_apiServiceUrl}FolderPacking/GetNextCartonNo");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> PostFolderPackingAsync(FolderCartonMaster master)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();

            var json = JsonConvert.SerializeObject(master);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"{_apiServiceUrl}FolderPacking/PostFolderPacking", content);
            var resultString = await response.Content.ReadAsStringAsync();
            return resultString;
        }
        catch (Exception ex)
        {
            return "Exception: " + ex.Message;
        }
    }
    public async Task<int> CheckDuplicateQR(string QRCode)
    {
        var result = 0;
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthStaticClass.AuthString);
            var response = await client.GetAsync(_apiServiceUrl + "FolderPacking/CheckDuplicateQR/" + QRCode.ToString());
            var content = await response.Content.ReadAsStringAsync();
            result =Convert.ToInt32( content);
        }
        catch (Exception)
        {
        }
        return result;
    }
    public async Task<string> GetCartonNoList()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(_apiServiceUrl + "FolderPacking/GetCartonNoList");
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }
    public async Task<JsonForFolderPackingList> LoadData(FolderPackingSearch _osearch)
    {
        var client = _httpClientFactory.CreateClient();

        var myContent = JsonConvert.SerializeObject(_osearch);
        var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
        var byteContent = new ByteArrayContent(buffer);
        byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        var response = await client.PostAsync(_apiServiceUrl + "FolderPacking/FolderPackingList", byteContent);
        var content = await response.Content.ReadAsStringAsync();

        var result = JsonConvert.DeserializeObject<JsonForFolderPackingList>(content);
        return result;
    }
    public async Task<string> GetUserList()
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(_apiServiceUrl + "User/GetUser");
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }
    public async Task<string> GetProductList(long subcategoryid)
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(_apiServiceUrl + "product/GetProductList/" + subcategoryid.ToString());
        var content = await response.Content.ReadAsStringAsync();
        return content;
    }
}
