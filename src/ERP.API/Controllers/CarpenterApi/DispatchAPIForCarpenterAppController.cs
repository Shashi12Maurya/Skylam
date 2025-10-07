using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class DispatchAPIForCarpenterAppController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        private readonly DispatchWebhookService _webhookService;
        private readonly object _httpClient;

		// private const string externalApiUrl = "https://app.skydecor.in/erpApi/api/insertBarcode";
		public DispatchAPIForCarpenterAppController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration, DispatchWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
			_webhookService = webhookService;
		}

        // GET api/values
        [Route("PostCompleteDispatch")]
        [HttpPost]
        public async Task<IActionResult> PostCompleteDispatch([FromBody] DispatchMaster value)
        {
            try
            {
                var MakeBarcodeToAppLive = _configuration.GetValue<int>("AppSettings:MakeBarcodeToAppLive");

                var ExistingDispatch = _context.DispatchMaster.FirstOrDefault(x =>
                    x.BuyerId == value.BuyerId &&
                    x.DispatchMasterId == value.DispatchMasterId &&
                    x.DispatchCompleteStatus == value.DispatchCompleteStatus);

                int DispatchCompleteStatus = 0;

                if (ExistingDispatch != null)
                {
                    if (value.DispatchCompleteStatus == 0)
                    {
                        var TotalScnnedQR = _context.DispatchChild
                            .Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId)
                            .Sum(x => x.Quantity);

                        ExistingDispatch.VehicleNo = value.VehicleNo;
                        ExistingDispatch.Driver = value.Driver;
                        ExistingDispatch.ContactNo = value.ContactNo;
                        ExistingDispatch.TotalQty = TotalScnnedQR;
                        ExistingDispatch.DispatchCompleteStatus = 1;
                        ExistingDispatch.DispatchCompleteDate = DateTime.Now;
                    }
                    else
                    {
                        ExistingDispatch.DispatchCompleteStatus = 2;
                        ExistingDispatch.DispatchCompleteDate = DateTime.Now;

                        var orders = _context.ViewDispatchOrderString
                            .FirstOrDefault(x => x.DispatchMasterId == value.DispatchMasterId);
                        ExistingDispatch.OrderNo = orders?.Orders;

                        if (MakeBarcodeToAppLive == 0)
                        {
                            var allQRList = _context.ViewDispatchForCarpenterApp
                                .Where(x => x.DispatchMasterId == value.DispatchMasterId)
                                .ToList();

                            var dispatchModels = allQRList.Select(onerecord => new DispatchForCarpenterAppModel
                            {
                                ERPRefID = onerecord.DispatchNo,
                                ProductCode = onerecord.ProductShortCode,
                                QRCode = onerecord.QRCode,
                                CouponValue = 50,
                                UserType = 1
                            }).ToList();

                            var apiResult = PostToCarpenterApp(dispatchModels).Result;

                            var log = new QRPostToAppLog
                            {
                                ERPRefID = ExistingDispatch.DispatchNo,
                                EntryDate = DateTime.Now,
                                UserId = 1,
                                ResponseOfAPI = apiResult
                            };
                            _context.QRPostToAppLog.Add(log);
                        }

                        var depoSetups = _context.DepotSetUp.Where(d => d.BuyerId == ExistingDispatch.BuyerId).ToList();

                        if (depoSetups.Any())
                        {
                            foreach (var depoSetup in depoSetups)
                            {
                                var childList = _context.DispatchChild
                                    .Where(x => x.DispatchMasterId == ExistingDispatch.DispatchMasterId)
                                    .ToList();

                                var dataToSend = ExistingDispatch;

                                var sendResult = await _webhookService.SendDispatchToAllFactoriesAsync(
                                    depoSetup.UrlBaseName,
                                    depoSetup.DBName,
                                    dataToSend
                                );
                            }
                        }



                    }

                    _context.DispatchMaster.Update(ExistingDispatch);
                    DispatchCompleteStatus = ExistingDispatch.DispatchCompleteStatus;
                }

                _context.SaveChanges();

                return Ok(new { StatusCode = 200, DispatchCompleteStatus = DispatchCompleteStatus });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }


        private async Task<string> PostToCarpenterApp(List<DispatchForCarpenterAppModel> model)
        {
            var externalApiUrl = _configuration.GetValue<string>("AppSettings:BarcodeToAppEndPoint");
            using (var client = new HttpClient())
            {
                var jsonContent = JsonConvert.SerializeObject(model);
                var byteContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(jsonContent));
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var response = await client.PostAsync(externalApiUrl, byteContent);
                var apiResult= await response.Content.ReadAsStringAsync();
                //var result = JsonConvert.DeserializeObject<string>(apiResult);
                //return result;
                return (apiResult);
            }
        }

        

        public class DispatchForCarpenterAppModel
        {
            public string ProductCode { get; set; }
            public string QRCode { get; set; }
            public int CouponValue { get; set; }
            public int UserType { get; set; }
            public string ERPRefID { get; set; }
        }

        public class ApiResponseModel
        {
            public string status { get; set; }
            public string message { get; set; }
        }

    }
}