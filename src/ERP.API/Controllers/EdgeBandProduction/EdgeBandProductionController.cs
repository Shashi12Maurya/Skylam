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
    public class EdgeBandProductionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public EdgeBandProductionController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }
        [HttpGet]
        [Route("GetProductForEdgeBand")]
        public IActionResult GetProductForEdgeBand()
        {
            try
            {
                var ProductForEdgeBand = _context.ViewProductForList
                                        .Where(x => x.ProductCategoryID == 113)
                                        .OrderBy(c => c.Name)
                                        .Select(x => new { Id = x.FitemId, Value = x.Name })
                                        .ToList();

                return Ok(ProductForEdgeBand);
            }
            catch (Exception ex)
            {

                return Ok(ex.InnerException);
            }
        }
        public long GetNewEdgeBandProductionChildId()
        {
            long EdgeBandProductionChildId = 0;
            var lastEdgeBandProductionChildId = _context.TblFolderProductionChild.OrderBy(x => x.FolderProductionChildId).LastOrDefault();
            EdgeBandProductionChildId = (lastEdgeBandProductionChildId == null ? 0 : lastEdgeBandProductionChildId.FolderProductionChildId) + 1;
            return EdgeBandProductionChildId;
        }
      
        private long GenerateBatchSNo(string prefix)
        {
            var lastBatch = _context.ProductOpStockDetails.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchSNo = (lastBatch == null ? 0 : lastBatch.BatchSNo) + 1;
            return BatchSNo;
        }
        private long GenerateFolderBatchSNo(string prefix)
        {
            var lastFolderBatch = _context.TblFolderProductionChild.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchFolderSNo = (lastFolderBatch == null ? 0 : lastFolderBatch.BatchSNo) + 1;
            return BatchFolderSNo;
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
        public IActionResult Post([FromBody] TblFolderProduction value)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");
                long FolderProductionId = 0;
                var lastproduction = _context.TblFolderProduction.OrderBy(x => x.FolderProductionId).LastOrDefault();
                FolderProductionId = (lastproduction == null ? 0 : lastproduction.FolderProductionId) + 1;
                value.FolderProductionId = FolderProductionId;
                List<TblFolderProductionChild> _lstTblFolderProductionChild=new List<TblFolderProductionChild>();
                List<ProductOpStockDetails> _lstproductOpStockDetails = new List<ProductOpStockDetails>();
                var qrprefix = _context.ViewProductForList.Where(x => x.FitemId == value.ProductId).FirstOrDefault().QRPrefix; //"F";// _context.ViewProductForList.Where(x => x.FitemId == value.ProductId).FirstOrDefault().QRPrefix;
                string prefix = "E";
                long BatchSNo = GenerateBatchSNo(prefix);
                long BatchFolderSNo = GenerateFolderBatchSNo(prefix);
                // Generate a unique BatchNo
                string batchNo = prefix + string.Format("{0:000}", BatchSNo);
                string batchFolderNo = prefix + string.Format("{0:000}", BatchFolderSNo);
                long FolderProductionChildId = GetNewEdgeBandProductionChildId();
                var generatedQRCodes = new HashSet<string>();
                var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId);

                for (int i = 0; i < value.NoOfCarten; i++)
                {
                    string qrCode;
                    do
                    {
                        qrCode = factoryId.ToString()+qrprefix + GenerateUniqueQRCode() + batchNo;
                    }
                    while (generatedQRCodes.Contains(qrCode));

                    generatedQRCodes.Add(qrCode);
                    var productOpStockDetails = new TblFolderProductionChild
                    {
                        FolderProductionChildId = FolderProductionChildId + i,
                        ProductId = value.ProductId,
                        RackId = value.RackID,
                        QRCode = qrCode,
                        FolderProductionEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = value.SessionYear,
                        UserId = value.UserId,
                        Verify = 1,
                        Quantity = 1,
                        BatchNo = batchFolderNo,
                        GradeCode = "A",
                        LoadId = "EdgeBand PRD",
                        SNo = (i + 1),
                        QRDispatchStatus = 0,
                        VerifiedBy = value.UserId,
                        VerifiedDate = DateTime.Now,
                        BatchSNo = BatchFolderSNo,
                        BatchPrefix = prefix,
                        SourceOfQR = 6,//6 for edgeband prd
                        ProductFromId = value.ProductFromId,
                    };
                    value.TblFolderProductionChild = _lstTblFolderProductionChild;
                    _lstTblFolderProductionChild.Add(productOpStockDetails);

                    var stock = new ProductOpStockDetails
                    {
                        ProductOpStockId = ++ProductOpStockId,
                        ProductId = value.ProductId,
                        RackId = value.RackID,
                        QRCode = qrCode,
                        ProductOpStockEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = value.SessionYear,
                        UserId = value.UserId,
                        Verify = 1,
                        Quantity = 1,
                        BatchNo = batchNo,
                        GradeCode = "A",
                        PRDQR = "NA",
                        Presss = "NA",
                        LoadId = "EdgeBand PRD",
                        Delite = 0,
                        SNo = (i + 1),
                        Reason = "",
                        QRDispatchStatus = 0,
                        VerifiedBy = value.UserId,
                        VerifiedDate = DateTime.Now,
                        ErrorCodeId = 0,
                        BatchSNo = BatchSNo,
                        BatchPrefix = prefix,
                        PRDId = 0,
                        SourceOfQR = 6,//6 for edgeband prd
                        OrderMasterId = 0,
                        ProductionPlanChildId = 0
                    };
                    _lstproductOpStockDetails.Add(stock);


                }
                value.TblFolderProductionChild = _lstTblFolderProductionChild;
                _context.TblFolderProduction.Add(value);
                _context.ProductOpStockDetails.AddRange(_lstproductOpStockDetails);
                _context.SaveChanges();
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                _oAPIPostResponse.DocId = FolderProductionId;
                _oAPIPostResponse.DocType = "EdgeBand";
                _oAPIPostResponse.DocDate =DateTime.Now.Date;
                _oAPIPostResponse.Status =200;
                _oAPIPostResponse.Message = "Records Saved Successfully";
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("GetStock/{edgebandid}")]
        public IActionResult GetStock(int edgebandid)
        {
            try
            {
                var edgebandstock = _context.ViewEdgeBandStock.Where(x => x.FItemId == edgebandid).FirstOrDefault();
                double stock = edgebandstock?.Stock ?? 0;
                return Ok(stock);
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("FolderStockList")]
        public IActionResult FolderStockList([FromBody] FolderPromotionalSearch _osearch)
        {
            try
            {

                IQueryable<FL_ViewFolderStock> query = _context.FL_ViewFolderStock;

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.FitemId == _osearch.ProductId);

                //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                //    query = query.Where(x => x.FolderProductionDate >= (_osearch.DateFrom) && x.FolderProductionDate <= _osearch.DateTo);

                //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                //    query = query.Where(x => x.FolderProductionDate == (_osearch.DateFrom));

                query = query.OrderBy(x => x.Code);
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

        [HttpPost]
        [Route("GetEdgeBandProductionList")]
        public IActionResult GetEdgeBandProductionList([FromBody] EdgeBandProductionSearch _osearch)
        {
            try
            {

                IQueryable<ViewFolderProductionList> query = _context.ViewFolderProductionList;

                if (_osearch.EdgeBandProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.EdgeBandProductId);
                if (_osearch.NewEdgeBandProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.NewEdgeBandProductId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.FolderProductionDate >= (_osearch.DateFrom) && x.FolderProductionDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.FolderProductionDate == (_osearch.DateFrom));

                query = query.OrderByDescending(x => x.FolderProductionId).ThenBy(x => x.ProductId);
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