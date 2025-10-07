using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class AcrylicProductionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public AcrylicProductionController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        [HttpGet]
        [Route("GetNewAcrylicProductionId")]
        public long GetNewAcrylicProductionId()
        {
            long ProductionId = 0;
            var lastAcrylicProductionIdId = _context.TblAcrylicProduction.OrderBy(x => x.AcrylicProductionId).LastOrDefault();
            ProductionId = (lastAcrylicProductionIdId == null ? 0 : lastAcrylicProductionIdId.AcrylicProductionId) + 1;
            return ProductionId;
        }
        [HttpGet]
        [Route("GetNewProductOpStockId")]
        public long GetNewProductOpStockId()
        {
            long ProductOpStockId = 0;
            var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
            ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId) + 1; 
            return ProductOpStockId;
        }

        
        private long GenerateBatchSNo(string prefix)
        {
            //var lastBatch = _context.TblFolderProductionChild.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            var lastBatch = _context.ProductOpStockDetails.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchSNo = (lastBatch == null ? 0 : lastBatch.BatchSNo) + 1;
            return BatchSNo;
        }

        private string GenerateUniqueQRCode()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var buffer = new byte[8];
                rng.GetBytes(buffer);
                var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 5);
                return qrCode;
            }
        }
        [HttpPost]
        public IActionResult Post([FromBody] TblAcrylicProduction value)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");

                // QR Prefix logic from product
                string qrprefix = _context.ViewProductForList
                                          .Where(x => x.FitemId == value.ProductId)
                                          .Select(x => x.QRPrefix)
                                          .FirstOrDefault() ?? "A";

                string prefix = "A";
                long batchSNo = GenerateBatchSNo(prefix);
                string batchNo = prefix + string.Format("{0:000}", batchSNo);

                var generatedQRCodes = new HashSet<string>();
                List<ProductOpStockDetails> productOpStockList = new List<ProductOpStockDetails>();
                long ProductOpStockId = GetNewProductOpStockId();
                value.EntryDate = DateTime.Now;
                _context.TblAcrylicProduction.Add(value);
                _context.SaveChanges();

                for (int i = 0; i < value.NOOfSheets; i++)
                {
                    string qrCode;
                    do
                    {
                        qrCode = factoryId + qrprefix + GenerateUniqueQRCode() + batchNo;
                    }
                    while (generatedQRCodes.Contains(qrCode));

                    generatedQRCodes.Add(qrCode);

                    var stock = new ProductOpStockDetails
                    {
                        ProductOpStockId= ProductOpStockId+i,
                        ProductId = value.ProductId,
                        RackId = value.RackID,
                        QRCode = qrCode,
                        ProductOpStockEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = value.SessionYear,
                        UserId = value.UserId,
                        Verify = 1,//verified set
                        Quantity = 1,
                        BatchNo = batchNo,
                        GradeCode = "A",
                        PRDQR = qrCode,
                        Presss = "", // Set if needed
                        LoadId = "ACR PRD",
                        Delite = 0,
                        SNo = i + 1,
                        Reason = "",
                        QRDispatchStatus = 0,
                        VerifiedBy = 0,
                        VerifiedDate = DateTime.Now,
                        ErrorCodeId = 0,
                        BatchSNo = batchSNo,
                        BatchPrefix = prefix,
                        PRDId = value.AcrylicProductionId, // ✅ Foreign key set here
                        SourceOfQR = 7, // 7 means PVC PRD
                        OrderMasterId = 0,
                        ProductionPlanChildId = 0
                    };

                    productOpStockList.Add(stock);
                }

                _context.ProductOpStockDetails.AddRange(productOpStockList);
                _context.SaveChanges();

                return Ok("Records Saved Successfully");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }




        [HttpGet]
        [Route("GetProductAcrylicList")]
        public IActionResult GetProductAcrylicList()
        {
            try
            {
                var productcodeandnamelist = _context.ViewProductForList
                                        //.Where(x => x.IsPromotionalItem == 1 && x.ProductCategoryName == "ACRYLIC SHEET")
                                        .OrderBy(c => c.Name)
                                        .Select(x => new { Id = x.FitemId, Value = x.Name })
                                        .ToList();

                return Ok(productcodeandnamelist);
            }
            catch (Exception ex)
            {

                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("GetAcrylicProductionList")]
        public IActionResult GetAcrylicProductionList([FromBody] AcrylicProductionSearch _osearch)
        {
            try
            {

                IQueryable<ViewAcrylicProductionList> query = _context.ViewAcrylicProductionList;

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);
                if (_osearch.RackID > 0)
                    query = query.Where(x => x.RackID == _osearch.RackID);
                if (_osearch.UserID > 0)
                    query = query.Where(x => x.UserId == _osearch.UserID);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.AcrylicProductionDate >= (_osearch.DateFrom) && x.AcrylicProductionDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.AcrylicProductionDate == (_osearch.DateFrom));

                query = query.OrderByDescending(x => x.AcrylicProductionId).ThenBy(x => x.ProductId);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
    }
}