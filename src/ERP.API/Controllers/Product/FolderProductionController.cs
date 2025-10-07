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
    public class FolderProductionController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public FolderProductionController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        public long GetNewFolderProductionChildId()
        {
            long FolderProductionChildId = 0;
            var lastFolderProductionChildId = _context.TblFolderProductionChild.OrderBy(x => x.FolderProductionChildId).LastOrDefault();
            FolderProductionChildId = (lastFolderProductionChildId == null ? 0 : lastFolderProductionChildId.FolderProductionChildId) + 1;
            return FolderProductionChildId;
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
                string prefix = "F";
                long BatchSNo = GenerateBatchSNo(prefix);
                long BatchFolderSNo = GenerateFolderBatchSNo(prefix);
                // Generate a unique BatchNo
                string batchNo = prefix + string.Format("{0:000}", BatchSNo);
                string batchFolderNo = prefix + string.Format("{0:000}", BatchFolderSNo);
                long FolderProductionChildId = GetNewFolderProductionChildId();
                var generatedQRCodes = new HashSet<string>();
                var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId);
                //for (int i = 0; i < value.NoOfCarten; i++)
                for (int i = 0; i < value.NOOfFolder; i++)
                {
                    string qrCode;
                    do
                    {
                        qrCode = factoryId.ToString()+ qrprefix + GenerateUniqueQRCode() + batchNo;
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
                        LoadId = "Folder PRD",
                        SNo = (i + 1),
                        QRDispatchStatus = 0,
                        VerifiedBy = value.UserId,
                        VerifiedDate = DateTime.Now,
                        BatchSNo = BatchFolderSNo,
                        BatchPrefix = prefix,
                        SourceOfQR = 5,
                        ProductFromId = value.ProductFromId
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
                        LoadId = "Folder PRD",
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
                        SourceOfQR = 5,//5 for folder prd
                        OrderMasterId = 0,
                        ProductionPlanChildId = 0
                    };
                    _lstproductOpStockDetails.Add(stock);


                }
                value.TblFolderProductionChild = _lstTblFolderProductionChild;
                _context.TblFolderProduction.Add(value);
                _context.ProductOpStockDetails.AddRange(_lstproductOpStockDetails);
                _context.SaveChanges();

                _context.SaveChanges();

                return Ok("Records Saved Successfully");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("GetProductForFolder")]
        public IActionResult GetProductForFolder()
        {
            try
            {
                var productcodeandnamelist = _context.ViewProductForList
                                        .Where(x => x.IsPromotionalItem == 1 && x.ProductCategoryName == "Folder") 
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
        [Route("FolderProductionList")]
        public IActionResult FolderProductionList([FromBody] FolderPromotionalSearch _osearch)
        {
            try
            {
                
                IQueryable<ViewProductOPStockSummary> query = _context.ViewProductOPStockSummary.Where(x => x.IsPromotionalItem == 1);

                ProductOpStockDetails _qrProduct = new ProductOpStockDetails();
                if (!string.IsNullOrEmpty(_osearch.QRCode))
                {
                    _qrProduct = _context.ProductOpStockDetails
                          .Where(x => x.QRCode == _osearch.QRCode)
                          .SingleOrDefault();
                    if (_qrProduct != null)
                        query = query.Where(x => x.BatchNo == _qrProduct.BatchNo && x.ProductId == _qrProduct.ProductId && x.RackId == _qrProduct.RackId && x.GradeCode == _qrProduct.GradeCode);
                }

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                if (_osearch.RackID > 0)
                    query = query.Where(x => x.RackId == _osearch.RackID);

                if (_osearch.UserID > 0)
                    query = query.Where(x => x.UserId == _osearch.UserID);

                if (!string.IsNullOrEmpty(_osearch.LoadId))
                    query = query.Where(x => x.LoadId.Contains(_osearch.LoadId));

                if (!string.IsNullOrEmpty(_osearch.BatchNo))
                    query = query.Where(x => x.BatchNo.Contains(_osearch.BatchNo));

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.ProductOpStockEntryDate >= (_osearch.DateFrom) && x.ProductOpStockEntryDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.ProductOpStockEntryDate == (_osearch.DateFrom));

                if (_osearch.CategoryId > 0)
                    query = query.Where(x => x.MasterBelongTo == _osearch.CategoryId);
                
                if (_osearch.SubCategoryId > 0)
                    query = query.Where(x => x.BelongTo == _osearch.SubCategoryId);

                if (_osearch.ProductStatusId > 0)
                    query = query.Where(x => x.ProductStatusId == _osearch.ProductStatusId);

               

                query = query.OrderByDescending(x => x.BatchNo).ThenBy(x => x.ProductId);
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

        [HttpGet]
        [Route("GetFolderPRDMultiBarcodePrint/{FolderPRDId}")]
        public IActionResult GetFolderPRDMultiBarcodePrint(long FolderPRDId)
        {
            try
            {
                IQueryable<ViewFolderProduction> query = _context.ViewFolderProduction.Where(x=>x.FolderProductionId == FolderPRDId);
                query = query.OrderByDescending(x => x.SNo);
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost]
        [Route("GetFolderProductionList")]
        public IActionResult GetFolderProductionList([FromBody] FolderPromotionalSearch _osearch)
        {
            try
            {

                IQueryable<ViewFolderProductionList> query = _context.ViewFolderProductionList;

                if (_osearch.FitemId > 0)
                    query = query.Where(x => x.ProductId == _osearch.FitemId);
                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);
                if (_osearch.RackID > 0)
                    query = query.Where(x => x.RackID == _osearch.RackID);
                if (_osearch.UserID > 0)
                    query = query.Where(x => x.UserId == _osearch.UserID);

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