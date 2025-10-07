using ERP.Api;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ProductOpeningStockController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public ProductOpeningStockController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }
        // GET api/values

        [HttpGet]
        [Route("GetProductOpStockDetails/{productid}")]
        public IActionResult GetProductOpStockDetails(long productid)
        {
            try
            {
                var todaydate = DateTime.Now.Date;
                return Ok(_context.ViewProductOpStockDetails.Where(x => x.ProductId == productid && x.ProductOpStockEntryDate.Date == todaydate).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetProductOPStockQRPrintBatchWise/{rackid}/{productid}")]
        //public IActionResult GetProductOPStockQRPrintBatchWise(String BatchNo, long rackid, long productid, string gradecode)
        //{
        //    try
        //    {
        //        return Ok((_context.ViewProductOpStockDetails.Where(x => x.BatchNo == BatchNo && x.RackId == rackid && x.ProductId == productid && x.GradeCode == gradecode)).ToList());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetProductQRPrintBatchWise/{productid}/{sheetsreturnId}/{sourceofqr}")]
        public IActionResult GetProductOPStockQRPrintBatchWise(long productid, String BatchNo, long sheetsreturnId, int sourceofqr)
        {
            try
            {
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails;
                if (!string.IsNullOrEmpty(BatchNo))
                    query = query.Where(x => x.BatchNo == BatchNo);
                if (productid > 0)
                {
                    query = query.Where(x => x.BatchNo == BatchNo && x.ProductId == productid);
                }
                if (sheetsreturnId > 0)
                {
                    query = query.Where(x => x.SourceOfQR == sourceofqr && x.PRDId == sheetsreturnId);
                }
                query = query.OrderBy(x => x.Delite).ThenByDescending(x => x.SNo);
                //query = query.OrderByDescending(x => x.SNo);
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetReturnSheetsMultiBarcodePrint/{sheetsreturnId}/{RangeFrom}/{RangeTo}")]
        public IActionResult GetProductOPStockQRPrintBatchWise(long sheetsreturnId, int RangeFrom, int RangeTo)
        {
            try
            {
                RangeFrom = (RangeFrom - 1);
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails.Where(x => x.PRDId == sheetsreturnId).OrderBy(x => x.ProductOpStockId).Skip(RangeFrom).Take((RangeTo - RangeFrom));
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        //[HttpGet]
        //[Route("GetProductQRPrintBatchWise/{productid}")]
        //public IActionResult GetProductOPStockQRPrintBatchWise(String BatchNo,long productid)
        //{
        //    try
        //    {
        //        return Ok((_context.ViewProductOpStockDetails.Where(x => x.BatchNo == BatchNo && x.ProductId == productid ) ).OrderByDescending(x => x.SNo).ToList());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetProductBarcodePrint")]
        public IActionResult GetProductBarcodePrint(string BarcCode)
        {
            try
            {
                return Ok(_context.ViewProductOpStockDetails.Where(x => x.QRCode == BarcCode).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductOpStockQRPrint/{productid}")]
        public IActionResult GetProductOpStockQRPrint(long productid)
        {
            try
            {
                var todaydate = DateTime.Now.Date;
                return Ok((_context.ViewProductOpStockDetails.Where(x => x.ProductId == productid && x.ProductOpStockEntryDate.Date == todaydate)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutProductMoveAwayByQR")]
        public IActionResult PutProductMoveAwayByQR([FromBody] ProductOpStockDetails value)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.QRCode);
                if (existingOpStock == null)
                {
                    return Ok(new { StatusCode = 400, Message = "QR Not Found" });
                }

                // Create a log entry
                var logEntry = new ProductMoveAwayLog
                {
                    QRCode = value.QRCode,
                    OldRackId = existingOpStock.RackId,
                    NewRackId = value.RackId,
                    MoveAwayTime = DateTime.Now,
                    UserId = value.UserId
                };

                existingOpStock.RackId = value.RackId;
                _context.ProductOpStockDetails.Update(existingOpStock);

                // Add the log entry to the database
                _context.ProductMoveAwayLog.Add(logEntry);
                _context.SaveChanges();

                return Ok(new { StatusCode = 200, Message = "Update Successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { StatusCode = 400, Message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductOpStockDetails value)
        {
            try
            {
                if (value.ProductOpStockId == 0)
                {
                    long ProductOpStockId = 0;
                    var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                    ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId) + 1;
                    value.ProductOpStockId = ProductOpStockId;
                    _context.ProductOpStockDetails.Add(value);
                }
                else
                {
                    var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.ProductOpStockId == value.ProductOpStockId).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                    ExistingOpStock.Verify = 1;
                    ExistingOpStock.RackId = value.RackId;
                    _context.ProductOpStockDetails.Update(ExistingOpStock);
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private long GenerateBatchSNo(string prefix)
        {
            var lastBatch = _context.ProductOpStockDetails.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchSNo = (lastBatch == null ? 0 : lastBatch.BatchSNo) + 1;
            return BatchSNo;
        }

        [Route("PostGenerateProductQRCode")]
        [HttpPost]
        public IActionResult PostGenerateProductQRCode([FromBody] ReturnSheetsGenerateQRModel _oReturnSheetsGenerateQRModel)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");

                var qrprefix = _context.ViewProductForList.Where(x => x.FitemId == _oReturnSheetsGenerateQRModel.ProductOpStockDetails.ProductId).FirstOrDefault().QRPrefix;
                var value = _oReturnSheetsGenerateQRModel.ProductOpStockDetails;
                if (value.Quantity == 0)
                {
                    return BadRequest("Please check Qty."); // Return BadRequest for validation errors
                }

                var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
                long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId);

                var newRecords = new List<ProductOpStockDetails>();
                var generatedQRCodes = new HashSet<string>();
                string prefix = "B";
                long BatchSNo = GenerateBatchSNo(prefix);
                // Generate a unique BatchNo
                string batchNo = prefix + string.Format("{0:000}", BatchSNo);
                var LoadId = "OP";
                long SheetsReturnid = 0;//If Source Of QR is 2(Return) then PRDId = returnId;
                var productdetails = _context.ProductDetails.Where(x => x.FitemId == value.ProductId).FirstOrDefault();
                if (productdetails == null)
                {
                    return BadRequest("Product Not found."); // Return BadRequest for validation errors
                }
                for (int i = 0; i < value.Quantity; i++)
                {
                    string qrCode;
                    do
                    {
                        qrCode = factoryId.ToString()+qrprefix + GenerateUniqueQRCode() + batchNo;
                    }
                    while (generatedQRCodes.Contains(qrCode));
                    //while (generatedQRCodes.Contains(qrCode) || _context.ProductOpStockDetails.AsNoTracking().Any(x => x.QRCode == qrCode));

                    generatedQRCodes.Add(qrCode);
                    if (value.SourceOfQR == 2)
                    {
                        var ExistingSheetsReturn = _context.SheetsReturnMaster.FirstOrDefault(x => x.SheetsReturnId == _oReturnSheetsGenerateQRModel.SheetsReturnId && x.BuyerId == _oReturnSheetsGenerateQRModel.BuyerId);
                        List<SheetsReturnChild> _lstSheetsReturnChild = new List<SheetsReturnChild>();
                        SheetsReturnChild sheetsreturnchild = new SheetsReturnChild();
                        if (ExistingSheetsReturn != null)
                        {
                            sheetsreturnchild = new SheetsReturnChild();
                            sheetsreturnchild.SheetsReturnId = _oReturnSheetsGenerateQRModel.SheetsReturnId;
                            sheetsreturnchild.QRCode = qrCode;
                            sheetsreturnchild.GradeCode = value.GradeCode;
                            sheetsreturnchild.Quantity = 1;
                            sheetsreturnchild.QRScanDateTime = DateTime.Now;
                            sheetsreturnchild.ProductId = value.ProductId;
                            sheetsreturnchild.OrderMasterId = 0;
                            sheetsreturnchild.ScanUserId = value.UserId;
                            sheetsreturnchild.GeneratedQR = 1;//for Generated QR =1 AND for old QR =0
                            _context.SheetsReturnChild.Add(sheetsreturnchild);
                            LoadId = ExistingSheetsReturn.SheetsReturnNo;
                            SheetsReturnid = ExistingSheetsReturn.SheetsReturnId;
                        }
                    }
                    var newRecord = new ProductOpStockDetails
                    {
                        ProductOpStockId = ++ProductOpStockId,
                        ProductId = value.ProductId,
                        RackId = value.RackId,
                        //QRCode = productdetails.Code, //qrCode, for thukral opticals
                        QRCode = qrCode,
                        ProductOpStockEntryDate = DateTime.Now.Date,
                        EntryDate = DateTime.Now,
                        SessionYear = DateTime.Now.Year.ToString(),
                        Verify = 1,
                        UserId = value.UserId, // Replace with actual user IDVerify = 0, // Initially set to unverifiedCopy other properties from value if necessary
                        Quantity = 1, // As each record represents one item
                        BatchNo = batchNo, // Set the BatchNo for all records
                        GradeCode = value.GradeCode,
                        //Presss = value.Presss,
                        //LoadId = value.LoadId, // Voucher No
                        //Delite = value.Delite,
                        //Reason = value.Reason,
                        //PRDQR= value.PRDQR,
                        Presss = "-",
                        LoadId = LoadId,// "OP", // Voucher No
                        Delite = 0,
                        Reason = "-",
                        PRDQR = "-",
                        SNo = i + 1,
                        VerifiedBy = 0,
                        VerifiedDate = DateTime.Now,
                        ErrorCodeId = 0,
                        BatchSNo = BatchSNo,
                        BatchPrefix = prefix,
                        PRDId = SheetsReturnid,//If Source Of QR is 2(Return) then PRDId = returnId; ELSE PRDId=0
                        SourceOfQR = value.SourceOfQR,
                        OrderMasterId = 0,// value.OrderMasterId,
                        ProductionPlanChildId = 0// value.ProductionPlanChildId
                    };
                    newRecords.Add(newRecord);
                }
                _context.ProductOpStockDetails.AddRange(newRecords);
                _context.SaveChanges();

                //return Ok("Records Saved");
                return Ok(new { StatusCode = 200, BatchNo = batchNo });
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private string GenerateUniqueQRCode()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var buffer = new byte[8];
                rng.GetBytes(buffer);
                //var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 10);
                var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 5);
                return qrCode;
            }
        }

        //private string GenerateBatchNo()
        //{
        //    //var uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8); // Short unique identifier
        //    //return $"BATCH-{DateTime.Now:yyyyMMdd}-{uniqueId}";

        //    // Simple incremental batch number logic
        //    var lastBatch = _context.ProductOpStockDetails.OrderByDescending(p => p.ProductOpStockId).FirstOrDefault();
        //    int nextBatchNo = (lastBatch == null ? 0 : int.Parse(lastBatch.BatchNo.TrimStart('B').TrimStart('0'))) + 1;
        //    return $"B{nextBatchNo:D4}"; // Example: B0001
        //}

        [HttpPost]
        [Route("ProductOpStockList")]
        public IActionResult ProductOpStockList([FromBody] ProductOpStockSearch _osearch)
        {
            try
            {
                IQueryable<ViewProductOPStockSummary> query = _context.ViewProductOPStockSummary;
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

                if (_osearch.BrandId > 0)
                    query = query.Where(x => x.BrandId == _osearch.BrandId);

                if (_osearch.FinishId > 0)
                    query = query.Where(x => x.FinishId == _osearch.FinishId);

                if (!string.IsNullOrEmpty(_osearch.LoadId))
                    query = query.Where(x => x.LoadId.Contains(_osearch.LoadId));
                // query = query.Where(x => x.LoadId == _osearch.LoadId);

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

                if (_osearch.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _osearch.MasterCode);

                if (!string.IsNullOrEmpty(_osearch.MasterFinish) && _osearch.MasterFinish != "-- Select --")
                    query = query.Where(x => x.MasterFinish == _osearch.MasterFinish);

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
        [Route("CheckDuplicate/{productid}/{rackid}")]
        public IActionResult CheckDuplicate(long productid, long rackid)
        {
            try
            {
                var existingRack = _context.ProductOpStockDetails.Where(x => x.ProductId == productid && x.RackId == rackid).FirstOrDefault();
                if (existingRack != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{userid}/{productid}/{rackid}")]
        public IActionResult Delete(string batchno, int userid, long productid, long rackid)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.Where(x => x.BatchNo == batchno && x.ProductId == productid && x.RackId == rackid).ToList();
                if (existingOpStock.Count > 0)
                {
                    // Check if any of the QR codes in existing stock have been dispatched
                    var qrCodes = existingOpStock.Select(x => x.QRCode).ToList();
                    var qrcheck = _context.DispatchChild.Where(x => qrCodes.Contains(x.QRCode)).ToList();
                    if (qrcheck.Count > 0)
                    {
                        return Ok("QR Already Dispatched");
                    }
                    foreach (var singlebatch in existingOpStock)
                    {
                        var logEntry = new ProductOpStockLog
                        {
                            BatchNo = singlebatch.BatchNo,
                            ProductId = singlebatch.ProductId,
                            RackId = singlebatch.RackId,
                            GradeCode = singlebatch.GradeCode,
                            QRCode = singlebatch.QRCode,
                            DeleteType = "Batch",
                            QRCodeDeleteDateTime = DateTime.Now,
                            UserId = userid,
                            ReasonForDelete = "Batch Delete By User",
                        };
                        _context.ProductOpStockLog.Add(logEntry);
                        _context.SaveChanges();
                    }
                    _context.ProductOpStockDetails.RemoveRange(existingOpStock);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteQRCode/{id}/{userid}")]
        public IActionResult DeleteQRCode(int id, int userid)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.Where(x => x.ProductOpStockId == id).FirstOrDefault();
                if (existingOpStock != null)
                {
                    var logEntry = new ProductOpStockLog
                    {
                        BatchNo = existingOpStock.BatchNo,
                        ProductId = existingOpStock.ProductId,
                        RackId = existingOpStock.RackId,
                        GradeCode = existingOpStock.GradeCode,
                        QRCode = existingOpStock.QRCode,
                        DeleteType = "Single",
                        QRCodeDeleteDateTime = DateTime.Now,
                        UserId = userid,
                        ReasonForDelete = "QRCode Delete By User",
                    };
                    _context.ProductOpStockLog.Add(logEntry);
                    _context.SaveChanges();
                    _context.ProductOpStockDetails.Remove(existingOpStock);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckQRCode")]
        public IActionResult CheckQRCode(string QRCode)
        {
            try
            {
                var existingQRCode = _context.ProductOpStockDetails.Where(x => x.QRCode == QRCode).FirstOrDefault();

                if (existingQRCode != null)
                    return Ok(1);
                else
                    return Ok(0);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckRackNo")]
        public IActionResult CheckRackNo(string RackQRCode)
        {
            try
            {
                var existingRackQRCode = _context.RackMaster.Where(x => x.RackNo == RackQRCode).FirstOrDefault();
                return Ok(existingRackQRCode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckProductCode")]
        public IActionResult CheckProductCode(string ProductQRCode)
        {
            try
            {
                var existingProductQRCode = _context.ViewProductOpStockDetails.Where(x => x.QRCode == ProductQRCode).FirstOrDefault();
                return Ok(existingProductQRCode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        public IQueryable<ViewOpStockDetails> Get()
        {
            return _context.ViewOpStockDetails.OrderByDescending(x => x.OpeningStockID).AsQueryable();
            //return _context.OpeningStockDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.OpeningStockDetails.Where(x => x.OpeningStockID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewOpStockDetails")]
        public IActionResult GetViewOpStockDetails(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewOpStockDetails.OrderByDescending(x => x.OpeningStockID));
                else
                    return Ok(_context.ViewOpStockDetails
                        .Where(x => x.CategoryName.Contains(search) || x.SubCategoryName.Contains(search) || x.Full_Name.Contains(search) || x.SupplierName.Contains(search) || x.RackNo.Contains(search))
                        .OrderByDescending(x => x.OpeningStockID));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewOpStockId")]
        public IActionResult GetNewOpStockId()
        {
            try
            {
                long OpStockId = 0;
                var lastOpStock = _context.OpeningStockDetails.OrderBy(x => x.OpeningStockID).LastOrDefault();
                OpStockId = (lastOpStock == null ? 0 : lastOpStock.OpeningStockID) + 1;
                return Ok(OpStockId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSupplierList/{ritemid}")]
        public IActionResult GetSupplierList(long ritemid)
        {
            try
            {
                var suppid = _context.RItemSupp.Where(x => x.RItem_Id == ritemid).Select(x => x.SupplierId).ToArray();

                object suppList;
                suppList = _context.SupplierDetails.Where(x => suppid.Contains(x.SupplierId))
                                         .OrderBy(c => c.SupplierName)
                                         .Select(x => new { Id = x.SupplierId, Value = x.SupplierName }).ToList();
                return Ok(suppList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOpStockDetails/{ritemid}")]
        public IActionResult GetOpStockDetails(long ritemid)
        {
            try
            {
                return Ok(_context.ViewOpStockDetails.Where(x => x.RitemID == ritemid));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] ProductOpStockDetails value)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == value.QRCode).FirstOrDefault();
                if (existingOpStock == null)
                {
                    return Ok("QR Not Found");
                }
                existingOpStock.Verify = 1;
                existingOpStock.RackId = value.RackId;
                _context.ProductOpStockDetails.Update(existingOpStock);
                _context.SaveChanges();
                return Ok("QR Verified");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ProductBarcodeDetails")]
        public IActionResult ProductBarcodeDetails(string ProductQRCode)
        {
            ViewProductOpStockDetails _oViewProductOpStockDetails = new ViewProductOpStockDetails();
            try
            {
                _oViewProductOpStockDetails = _context.ViewProductOpStockDetails.Where(x => x.QRCode == ProductQRCode).FirstOrDefault();
                return Ok(_oViewProductOpStockDetails);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateOPStockRate")]
        public IActionResult UpdateOPStockRate([FromBody] List<OpeningStockDetails> value)
        {
            try
            {
                foreach (var onerow in value.ToList())
                {
                    var existingOpStock = _context.OpeningStockDetails.Where(x => x.OpeningStockID == onerow.OpeningStockID).FirstOrDefault();
                    if (existingOpStock == null)
                    {
                        return Ok("Not Found");
                    }
                    existingOpStock.Rate = onerow.Rate;
                    existingOpStock.Amount = onerow.Amount;
                    _context.OpeningStockDetails.Update(existingOpStock);
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("ProductStockList")]
        //public async Task<IActionResult> ProductStockList([FromBody] ProductOpStockSearch _osearch)
        //{
        //    IQueryable<ViewProductStock> query = _context.ViewProductStock;

        //    if (_osearch.ProductId > 0)
        //        query = query.Where(x => x.FitemId == _osearch.ProductId);

        //    if (_osearch.CategoryId > 0)
        //        query = query.Where(x => x.MasterBelongTo == _osearch.CategoryId);

        //    if (_osearch.SubCategoryId > 0)
        //        query = query.Where(x => x.BelongTo == _osearch.SubCategoryId);

        //    if (_osearch.BrandId > 0)
        //        query = query.Where(x => x.BrandId == _osearch.BrandId);

        //    if (_osearch.ProductStatusId > 0)
        //        query = query.Where(x => x.ProductStatusId == _osearch.ProductStatusId);

        //    if (_osearch.FinishId > 0)
        //        query = query.Where(x => x.FinishId == _osearch.FinishId);

        //    if (!string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --")
        //        query = query.Where(x => x.GradeCode.Contains(_osearch.GradeCode));

        //    if (_osearch.ThicknessId > 0)
        //        query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);

        //    if (_osearch.Stock == 1)
        //        query = query.Where(x => x.CurrentStock > 0);

        //    if (_osearch.Stock == 2)
        //        query = query.Where(x => x.CurrentStock == 0);

        //    if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
        //        query = query.Where(x => x.ItemCode == _osearch.MasterCode);

        //    if (!string.IsNullOrEmpty(_osearch.MasterFinish) && _osearch.MasterFinish != "-- Select --")
        //        query = query.Where(x => x.MasterFinish == _osearch.MasterFinish);

        //    query = query.OrderBy(x => x.FitemId).ThenBy(x => x.Code);

        //    int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //    int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //    int recordsTotal = await query.CountAsync();

        //    var record = await query.Skip(skip)
        //                            .Take(pageSize)
        //                            .Select(x => new
        //                            {
        //                                x.FitemId,
        //                                x.Code,
        //                                x.GradeCode,
        //                                x.CurrentStock,
        //                                x.MRP,
        //                                CostPrice = Math.Round(x.MRP * (0.8), 2),
        //                                StockValue = Math.Round((x.MRP * (0.8)) * x.CurrentStock, 2), // Round to 2 decimal places
        //                                x.MasterBelongTo,
        //                                x.BelongTo,
        //                                x.ProductStatusId,
        //                                x.FinishId,
        //                                x.ProductCategoryName,
        //                                x.ProductSubCategoryName,
        //                                x.ProductStatusName,
        //                                x.MFName,
        //                                x.BrandId,
        //                                x.BrandName,
        //                                x.THName,
        //                                x.ItemCode,
        //                                x.MasterFinish
        //                            })
        //                            .ToListAsync();

        //    var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //    return Ok(jsonData);
        //}
        [HttpPost]
        [Route("ProductStockList")]
        public async Task<IActionResult> ProductStockList([FromBody] ProductOpStockSearch _osearch)
        {

            var parameters = new List<SqlParameter>
            {
                // Adding parameters based on the filters
                new SqlParameter("@MasterBelongTo", _osearch.CategoryId > 0 ? (object)_osearch.CategoryId : DBNull.Value),
                new SqlParameter("@BelongTo", _osearch.SubCategoryId > 0 ? (object)_osearch.SubCategoryId : DBNull.Value),
                new SqlParameter("@MasterCode", !string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --" ? (object)_osearch.MasterCode : DBNull.Value),
                new SqlParameter("@ProductId", _osearch.ProductId > 0 ? (object)_osearch.ProductId : DBNull.Value),
                new SqlParameter("@BrandId", _osearch.BrandId > 0 ? (object)_osearch.BrandId : DBNull.Value),
                new SqlParameter("@FinishId", _osearch.FinishId > 0 ? (object)_osearch.FinishId : DBNull.Value),
                new SqlParameter("@ThicknessId", _osearch.ThicknessId > 0 ? (object)_osearch.ThicknessId : DBNull.Value),
                new SqlParameter("@ProductStatusId", _osearch.ProductStatusId > 0 ? (object)_osearch.ProductStatusId : DBNull.Value),
                new SqlParameter("@GradeCode", !string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --" ? (object)_osearch.GradeCode : DBNull.Value),
                new SqlParameter("@MasterFinish", !string.IsNullOrEmpty(_osearch.MasterFinish) && _osearch.MasterFinish != "-- Select --" ? (object)_osearch.MasterFinish : DBNull.Value),
                new SqlParameter("@Stock", _osearch.Stock > 0 ? (object)_osearch.Stock : DBNull.Value),
               
                // Adding the AsOnDate parameter
                //parameters.Add(new SqlParameter("@AsOnDate", _osearch.AsOnDate));  // or DateTime.UtcNow for UTC date
               // new SqlParameter("@AsOnDate", "1/oct/2024")
                new SqlParameter("@AsOnDate", _osearch.AsOnDate)
            };

            // Log the parameters
            Console.WriteLine("Executing SQL Query: EXEC SP_ProductStockAsOnDate");
            foreach (var param in parameters)
            {
                Console.WriteLine($"{param.ParameterName}: {param.Value}");
            }

            try
            {
                // Call the stored procedure using FromSqlRaw and map the result to your ViewProductStock model
                var records = await _context.ViewProductStock
                    .FromSqlRaw("EXEC SP_ProductStockAsOnDate @MasterBelongTo, @BelongTo, @MasterCode, @ProductId, @BrandId, @FinishId, @ThicknessId, @ProductStatusId, @GradeCode, @MasterFinish,@Stock, @AsOnDate",
                        parameters.ToArray())
                    .ToListAsync();

                //var jsonData = new { data = records };
                //return Ok(jsonData);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = records.Count;

                var paginatedRecords = records.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = records };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                // Log the exception or return a more detailed error message
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }

        //[HttpPost]
        //[Route("ProductStockList")]
        //public async Task<IActionResult> ProductStockList([FromBody] ProductOpStockSearch _osearch)
        //{
        //    var parameters = new List<SqlParameter>();

        //    // Adding only the active parameter based on the filter
        //    if (_osearch.CategoryId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@MasterBelongTo", _osearch.CategoryId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@MasterBelongTo", DBNull.Value));
        //    }

        //    if (_osearch.SubCategoryId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@BelongTo", _osearch.SubCategoryId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@BelongTo", DBNull.Value));
        //    }
        //    if (!string.IsNullOrEmpty(_osearch.MasterCode) || _osearch.MasterCode != "-- Select --")
        //    {
        //        parameters.Add(new SqlParameter("@MasterCode", _osearch.MasterCode));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@MasterCode", DBNull.Value));
        //    }
        //    if (_osearch.ProductId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@ProductId", _osearch.ProductId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@ProductId", DBNull.Value));
        //    }
        //    if (_osearch.BrandId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@BrandId", _osearch.BrandId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@BrandId", DBNull.Value));
        //    }

        //    if (_osearch.FinishId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@FinishId", _osearch.FinishId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@FinishId", DBNull.Value));
        //    }

        //    if (_osearch.ThicknessId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@ThicknessId", _osearch.ThicknessId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@ThicknessId", DBNull.Value));
        //    }

        //    if (_osearch.ProductStatusId > 0)
        //    {
        //        parameters.Add(new SqlParameter("@ProductStatusId", _osearch.ProductStatusId));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@ProductStatusId", DBNull.Value));
        //    }

        //    if (!string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --")
        //    {
        //        parameters.Add(new SqlParameter("@GradeCode", _osearch.GradeCode));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@GradeCode", DBNull.Value));
        //    }

        //    if (!string.IsNullOrEmpty(_osearch.MasterFinish) && _osearch.MasterFinish != "-- Select --")
        //    {
        //        parameters.Add(new SqlParameter("@MasterFinish", _osearch.MasterFinish));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@MasterFinish", DBNull.Value));
        //    }

        //    //Extract year, month, day, hour, minute, second from _osearch.AsOnDate
        //   var year = _osearch.AsOnDate.Year;
        //    var month = _osearch.AsOnDate.Month;
        //    var date = _osearch.AsOnDate.Date; // Date will reset to midnight (00:00:00)
        //    var hour = _osearch.AsOnDate.Hour;
        //    var minute = _osearch.AsOnDate.Minute;
        //    var second = _osearch.AsOnDate.Second;
        //  //  DateTime completeDate = new DateTime(year, month, date.Day, hour, minute, second);
        //    DateTime completeDate = new DateTime(2025, 1, 16, 0, 0, 0);
        //    string formattedDate = completeDate.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        //    if (_osearch.ChkAsOnDateInt == 1)
        //    {
        //        //parameters.Add(new SqlParameter("@AsOnDate", formattedDate));
        //        parameters.Add(new SqlParameter("@AsOnDate", formattedDate));
        //    }
        //    else
        //    {
        //        parameters.Add(new SqlParameter("@AsOnDate", DBNull.Value));
        //    }
        //    //parameters.Add(new SqlParameter("@MasterBelongTo", DBNull.Value));
        //    //parameters.Add(new SqlParameter("@BelongTo", DBNull.Value));
        //    //parameters.Add(new SqlParameter("@MasterCode", DBNull.Value));
        //    //parameters.Add(new SqlParameter("@ProductId", DBNull.Value));
        //    // parameters.Add(new SqlParameter("@BrandId", DBNull.Value));
        //    // parameters.Add(new SqlParameter("@FinishId", DBNull.Value));
        //    // parameters.Add(new SqlParameter("@ThicknessId", DBNull.Value));
        //    // parameters.Add(new SqlParameter("@ProductStatusId", DBNull.Value));
        //    // parameters.Add(new SqlParameter("@GradeCode", DBNull.Value));
        //    //parameters.Add(new SqlParameter("@MasterFinish", DBNull.Value));
        //    //parameters.Add(new SqlParameter("@AsOnDate", DBNull.Value));
        //    var records = await _context.ViewProductStock
        //        .FromSqlRaw("EXEC SP_ProductStockAsOnDate @MasterBelongTo, @BelongTo, @MasterCode, @ProductId, @BrandId, @FinishId, @ThicknessId, @ProductStatusId, @GradeCode, @MasterFinish, @AsOnDate",
        //            parameters.ToArray())
        //        .ToListAsync();


        //    int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //    int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //    int recordsTotal = records.Count;

        //    var paginatedRecords = records.Skip(skip).Take(pageSize).ToList();

        //   // var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = paginatedRecords };
        //    var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = records };
        //    return Ok(jsonData);
        //}


        [HttpGet]
        [Route("GetProductOPStockQRPrintBatchWise/{rackid}/{productid}")]
        public IActionResult GetProductOPStockQRPrintBatchWise(String BatchNo, long rackid, long productid, string gradecode)
        {
            try
            {
                return Ok((_context.ViewProductOpStockDetails.Where(x => x.BatchNo == BatchNo && x.RackId == rackid && x.ProductId == productid && x.GradeCode == gradecode)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateRack")]
        public IActionResult UpdateRack([FromBody] List<ProductOpStockDetails> value)
        {
            try
            {
                foreach (var onerow in value.ToList())
                {
                    var existingOpStock = _context.ProductOpStockDetails.Where(x => x.ProductOpStockId == onerow.ProductOpStockId).FirstOrDefault();
                    if (existingOpStock == null)
                    {
                        return Ok("Not Found");
                    }
                    existingOpStock.RackId = onerow.RackId;
                    _context.ProductOpStockDetails.Update(existingOpStock);
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutGradeChangeByQR")]
        public IActionResult PutGradeChangeByQR([FromBody] ProductOpStockDetails value)
        {
            try
            {
                var existingOpStock = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.QRCode);
                if (existingOpStock == null)
                {
                    return Ok(new { StatusCode = 400, Message = "QR Not Found" });
                }

                // Create a log entry
                var logEntry = new GradeChangeLog
                {
                    QRCode = value.QRCode,
                    OldRackId = existingOpStock.RackId,
                    NewRackId = value.RackId,
                    OldGradeCode = existingOpStock.GradeCode,
                    NewGradeCode = value.GradeCode,
                    GradeUpdateTime = DateTime.Now,
                    UserId = value.UserId
                };

                existingOpStock.RackId = value.RackId;
                existingOpStock.GradeCode = value.GradeCode;
                _context.ProductOpStockDetails.Update(existingOpStock);

                // Add the log entry to the database
                _context.GradeChangeLog.Add(logEntry);
                _context.SaveChanges();

                return Ok(new { StatusCode = 200, Message = "Update Successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { StatusCode = 400, Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("MinMaxLevelReport")]
        public async Task<IActionResult> MinMaxLevelReport([FromBody] ProductOpStockSearch _osearch)
        {
            IQueryable<ViewProductStock> query = _context.ViewProductStock.Where(x => x.CurrentStock < x.Minlevel && x.Minlevel > 0);

            if (_osearch.ProductId > 0)
                query = query.Where(x => x.FitemId == _osearch.ProductId);

            if (!string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --")
                query = query.Where(x => x.GradeCode.Contains(_osearch.GradeCode));

            query = query.OrderBy(x => x.FitemId).ThenBy(x => x.Code);

            int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
            int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
            int recordsTotal = await query.CountAsync();

            var record = await query.Skip(skip)
                                    .Take(pageSize)
                                    .Select(x => new
                                    {
                                        x.FitemId,
                                        x.Code,
                                        x.GradeCode,
                                        x.CurrentStock,
                                        x.MRP,
                                        x.Minlevel,
                                        x.MaxLevel,
                                        StockValue = x.MRP * x.CurrentStock // Calculate stockValue here
                                    })
                                    .ToListAsync();

            var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
            return Ok(jsonData);
        }


        [HttpGet]
        [Route("CheckProductQRCode")]
        public IActionResult CheckProductQRCode(string QRCode)
        {
            if (string.IsNullOrEmpty(QRCode))
            {
                return BadRequest(new { StatusCode = 400, message = "QRCode is required" });
            }
            try
            {
                // Check if the QRCode exists in ProductOpStockDetails
                var QRCodeCheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == QRCode);
                if (QRCodeCheck == null)
                {
                    return NotFound(new { StatusCode = 404, message = "Invalid QR" });
                }

                // Check if the QRCode exists in DispatchChild and the DispatchMaster status
                var qrcheck = _context.DispatchChild.FirstOrDefault(x => x.QRCode == QRCode && x.ProductId == QRCodeCheck.ProductId);
                if (qrcheck != null)
                {
                    return NotFound(new { StatusCode = 404, message = "QR Already Dispatch" });
                }
                // Retrieve product code
                var productDetails = _context.ProductDetails.FirstOrDefault(x => x.FitemId == QRCodeCheck.ProductId);
                var productcode = productDetails != null ? productDetails.Code : "Unknown";
                var productid = productDetails != null ? productDetails.FitemId : 0;

                return Ok(new { StatusCode = 200, productcode, productid });
            }
            catch (Exception ex)
            {
                // Log the exception if necessary
                return StatusCode(500, new { StatusCode = 500, message = "An error occurred", error = ex.Message });
            }
        }

        [Route("DeleteProductByQR")]
        [HttpPost]
        public IActionResult DeleteProductByQR([FromBody] ProductOpStockLog value)
        {
            try
            {
                // Check if the QRCode exists in ProductOpStockDetails
                var QRCodeCheck = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.QRCode);
                if (QRCodeCheck == null)
                {
                    return NotFound(new { StatusCode = 404, message = "Invalid QR" });
                }

                // Check if the QRCode exists in DispatchChild and the DispatchMaster status
                var qrcheck = _context.DispatchChild.FirstOrDefault(x => x.QRCode == value.QRCode && x.ProductId == QRCodeCheck.ProductId);
                if (qrcheck != null)
                {
                    return NotFound(new { StatusCode = 404, message = "QR Already Dispatch" });
                }

                if (QRCodeCheck != null)
                {
                    var newRecord = new ProductOpStockLog
                    {
                        BatchNo = QRCodeCheck.BatchNo,
                        RackId = QRCodeCheck.RackId,
                        GradeCode = QRCodeCheck.GradeCode,
                        DeleteType = "QR",
                        ProductId = value.ProductId,
                        QRCode = value.QRCode,
                        QRCodeDeleteDateTime = DateTime.Now,
                        ReasonForDelete = value.ReasonForDelete,
                        UserId = value.UserId,
                    };
                    _context.ProductOpStockLog.Add(newRecord);
                    _context.SaveChanges();
                    _context.ProductOpStockDetails.Remove(QRCodeCheck);
                    _context.SaveChanges();
                }
                return Ok(new { StatusCode = 200 });
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("MinimumLevelReport")]
        public async Task<IActionResult> MinimumLevelReport([FromBody] ProductOpStockSearch _osearch)
        {
            IQueryable<ViewProductMinLevelReport> query = _context.ViewProductMinLevelReport;

            if (_osearch.ProductId > 0)
                query = query.Where(x => x.FitemId == _osearch.ProductId);

            if (!string.IsNullOrEmpty(_osearch.GradeCode) && _osearch.GradeCode != "-- Select --")
                query = query.Where(x => x.GradeCode.Contains(_osearch.GradeCode));

            query = query.OrderBy(x => x.FitemId).ThenBy(x => x.Code);

            int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
            int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
            int recordsTotal = await query.CountAsync();

            var record = await query.Skip(skip)
                                    .Take(pageSize)
                                    .Select(x => new
                                    {
                                        x.FitemId,
                                        x.Code,
                                        x.GradeCode,
                                        x.CurrentStock,
                                        //x.MRP,
                                        x.Minlevel,
                                        //x.MaxLevel,
                                        //StockValue = x.MRP * x.CurrentStock // Calculate stockValue here
                                    })
                                    .ToListAsync();

            var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
            return Ok(jsonData);
        }


        [HttpPost]
        [Route("DeleteProductQRList")]
        public IActionResult DeleteProductQRList([FromBody] ProductOpStockSearch _search)
        {
            try
            {
                IQueryable<ViewProductOpStockLog> query = _context.ViewProductOpStockLog;

                if (_search.ProductOpStockLogId > 0)
                    query = query.Where(x => x.ProductOpStockLogId == _search.ProductOpStockLogId);
                if (_search.ProductId > 0)
                    query = query.Where(x => x.FitemId == _search.ProductId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserId == _search.UserID);
                if (!string.IsNullOrEmpty(_search.BatchNo))
                    query = query.Where(x => x.BatchNo.Contains(_search.BatchNo));

                if (!string.IsNullOrEmpty(_search.QRCode))
                    query = query.Where(x => x.QRCode.Contains(_search.QRCode));
                if (!string.IsNullOrEmpty(_search.ReasonForDelete))
                    query = query.Where(x => x.ReasonForDelete.Contains(_search.ReasonForDelete));
                if (!string.IsNullOrEmpty(_search.Name))
                    query = query.Where(x => x.Name.Contains(_search.Name));

                if (_search.ChkQRCodeDeleteDateTimeFromInt == 1 && _search.ChkQRCodeDeleteDateTimeToInt == 1)
                    query = query.Where(x => x.QRCodeDeleteDateTime.Date >= (_search.QRCodeDeleteDateTimeFrom) && x.QRCodeDeleteDateTime.Date <= _search.QRCodeDeleteDateTimeTo);
                if (_search.ChkQRCodeDeleteDateTimeFromInt == 1 && _search.ChkQRCodeDeleteDateTimeToInt == 0)
                    query = query.Where(x => x.QRCodeDeleteDateTime.Date == (_search.QRCodeDeleteDateTimeFrom));

                query = query.OrderByDescending(x => x.ProductOpStockLogId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ProductGradeChangeList")]
        public IActionResult ProductGradeChangeList([FromBody] ProductOpStockSearch _search)
        {
            try
            {
                IQueryable<ViewGradeChangeLog> query = _context.ViewGradeChangeLog;

                if (_search.ProductOpStockLogId > 0)
                    query = query.Where(x => x.GradeChangeLogId == _search.GradeChangeLogId);
                if (_search.ProductId > 0)
                    query = query.Where(x => x.GradeChangeLogId == _search.ProductId);
                if (_search.ProductId > 0)
                    query = query.Where(x => x.FitemId == _search.ProductId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserId == _search.UserID);

                if (!string.IsNullOrEmpty(_search.QRCode))
                    query = query.Where(x => x.QRCode.Contains(_search.QRCode));

                if (!string.IsNullOrEmpty(_search.OldGradeCode))
                    query = query.Where(x => x.OldGradeCode.Contains(_search.OldGradeCode));
                if (!string.IsNullOrEmpty(_search.NewGradeCode))
                    query = query.Where(x => x.NewGradeCode.Contains(_search.NewGradeCode));

                if (_search.ChkGradeUpdateTimeFromInt == 1 && _search.ChkGradeUpdateTimeToInt == 1)
                    query = query.Where(x => x.GradeUpdateTime.Date >= (_search.GradeUpdateTimeFrom) && x.GradeUpdateTime.Date <= _search.GradeUpdateTimeTo);
                if (_search.ChkGradeUpdateTimeFromInt == 1 && _search.ChkGradeUpdateTimeToInt == 0)
                    query = query.Where(x => x.GradeUpdateTime.Date == (_search.GradeUpdateTimeFrom));

                query = query.OrderByDescending(x => x.GradeChangeLogId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ProductRackChangeList")]
        public IActionResult ProductRackChangeList([FromBody] ProductOpStockSearch _search)
        {
            try
            {
                IQueryable<ViewProductRackChangeLog> query = _context.ViewProductRackChangeLog;

                if (_search.ProductMoveAwayLogId > 0)
                    query = query.Where(x => x.ProductMoveAwayLogId == _search.ProductMoveAwayLogId);

                if (_search.ProductId > 0)
                    query = query.Where(x => x.FitemId == _search.ProductId);
                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (_search.UserID > 0)
                    query = query.Where(x => x.UserId == _search.UserID);

                if (!string.IsNullOrEmpty(_search.QRCode))
                    query = query.Where(x => x.QRCode.Contains(_search.QRCode));


                if (_search.ChkMoveAwayTimeFromInt == 1 && _search.ChkMoveAwayTimeToInt == 1)
                    query = query.Where(x => x.MoveAwayTime.Date >= (_search.MoveAwayTimeFrom) && x.MoveAwayTime.Date <= _search.MoveAwayTimeTo);
                if (_search.ChkMoveAwayTimeFromInt == 1 && _search.ChkMoveAwayTimeToInt == 0)
                    query = query.Where(x => x.MoveAwayTime.Date == (_search.MoveAwayTimeFrom));

                query = query.OrderByDescending(x => x.ProductMoveAwayLogId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetQRCodeList")]
        public IActionResult GetQRCodeList(string QRCode)
        {
            try
            {
                return Ok(_context.ViewProductOpStockDetails.Where(x => x.QRCode == QRCode).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetDispatchList")]
        public IActionResult GetDispatchList(string QRCode)
        {
            try
            {
                return Ok(_context.ViewDispatchDeatils.Where(x => x.QRCode == QRCode).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetQcScanVerified/{QRCode}/{VerifiedBy}/{ErrorCodeId}/{GradeCode}")]
        public IActionResult GetQcScanVerified(string QRCode, int VerifiedBy, long ErrorCodeId, string GradeCode)
        {
            try
            {
                var product = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == QRCode);
                if (product != null)
                {
                    if (product.Verify == 1)
                    {
                        return Ok(new { StatusCode = 201, Message = "QR Code is already verified" });
                    }
                    else
                    {
                        product.Verify = 1;
                        product.GradeCode = GradeCode;
                        product.ErrorCodeId = ErrorCodeId;
                        product.VerifiedDate = DateTime.Now;
                        product.VerifiedBy = VerifiedBy;
                        _context.SaveChanges();
                        return Ok(new { StatusCode = 200, Message = "QR Code successfully verified" });
                    }
                }
                else
                {
                    return Ok(new { StatusCode = 404, Message = "QR Code not found" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "An error occurred: " + ex.Message });
            }
        }

        [HttpGet]
        [Route("GetSourceOfQRList")]
        public IActionResult GetSourceOfQRList()
        {
            try
            {
                object sourceofqr = _context.TblSourceOfQR
                    .OrderBy(c => c.SourceOfQRId)
                    .Select(x => new { Id = x.SourceOfQRId, Value = x.SourceOfQRType }).ToList(); // 1 FOR OP , 2 FOR Return,3 FOR ERP PRD , 4 FOR Daily QC
                return Ok(sourceofqr);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        //private long NewQCId()
        //{
        //    long QCId = 0;
        //    var RunningQC = _context.ProductionQCVerifyMaster.Where(x => x.QCCompleteStatus == 0).OrderBy(X => X.QCId).LastOrDefault();
        //    if (RunningQC == null)
        //    {
        //        var lastQC = _context.ProductionQCVerifyMaster.OrderBy(X => X.QCId).LastOrDefault();
        //        QCId = (lastQC == null ? 0 : lastQC.QCId) + 1;
        //    }
        //    else
        //    {
        //        QCId = RunningQC.QCId;
        //    }
        //    return QCId;
        //}
        private ProductionQCVerifyMaster NewQCId()
        {
            long QCId = 0;
            long QCVerifyId = 0;
            //var RunningQC = _context.ProductionQCVerifyMaster.Where(x => x.QCCompleteStatus == 0).OrderBy(X => X.QCId).LastOrDefault();
            //var RunningQC = _context.ProductionQCVerifyMaster.OrderBy(X => X.QCId).LastOrDefault();
            //if (RunningQC == null)
            //{
            var lastQC = _context.ProductionQCVerifyMaster.OrderBy(X => X.QCId).LastOrDefault();
            QCId = (lastQC == null ? 0 : lastQC.QCId) + 1;
            var lastqc = _context.ProductionQCVerifyMaster.OrderBy(X => X.QCVerifyId).LastOrDefault();
            QCVerifyId = (lastqc == null ? 0 : lastqc.QCVerifyId) + 1;

            ProductionQCVerifyMaster _oProductionQCVerifyMaster = new ProductionQCVerifyMaster();
            _oProductionQCVerifyMaster.QCVerifyId = QCVerifyId;
            _oProductionQCVerifyMaster.QCId = QCId;
            _oProductionQCVerifyMaster.QCCompleteStatus = 0;
            _oProductionQCVerifyMaster.QCCompleteDate = DateTime.Now.Date;
            _oProductionQCVerifyMaster.SessionYear = Helper.Create_Session();
            _oProductionQCVerifyMaster.UserId = 0;
            _oProductionQCVerifyMaster.EntryDate = DateTime.Now;
            _oProductionQCVerifyMaster.PressId = 1;
            _oProductionQCVerifyMaster.Remarks = "-";
            if (DateTime.Now.Hour < 8)
            {
                _oProductionQCVerifyMaster.QCDate = DateTime.Now.Date.AddDays(-1);
            }
            else
            {
                _oProductionQCVerifyMaster.QCDate = DateTime.Now.Date;
            }
            _context.ProductionQCVerifyMaster.Add(_oProductionQCVerifyMaster);
            _context.SaveChanges();
            return _oProductionQCVerifyMaster;
            //}
            //else
            //{
            //    QCId = RunningQC.QCId;
            //    QCVerifyId = RunningQC.QCVerifyId;
            //    return RunningQC;
            //}
        }

        [HttpPost]
        [Route("PostQCVerify")]
        public IActionResult PostQCVerify([FromBody] ProductionQCVerifyMaster value)
        {
            try
            {
                long QCVerifyId = 0;
                long QCId = 0;
                int TotalScannedQty = 0;
                var productCode = "";
                if (value != null)
                {
                    QCVerifyId = value.QCVerifyId;
                    //QCId = NewQCId();
                    var checkqcverify = _context.ProductionQCVerifyChild.FirstOrDefault(x => x.QRCode == value.ProductionQCVerifyChild.FirstOrDefault().QRCode);

                    if (checkqcverify != null)
                    {
                        return Ok(new { StatusCode = 201, Message = "QR Code is already verified!", QCVerifyId, QCId, TotalScannedQty });
                    }
                    else
                    {
                        var productopstock = _context.ProductOpStockDetails.FirstOrDefault(x => x.QRCode == value.ProductionQCVerifyChild.FirstOrDefault().QRCode);
                        if (productopstock == null)
                        {
                            return Ok(new { StatusCode = 404, Message = "QR Code not found", QCVerifyId, QCId, TotalScannedQty });
                        }
                        if (productopstock.Verify == 1)
                        {
                            return Ok(new { StatusCode = 201, Message = "QR Code is already verified!", QCVerifyId, QCId, TotalScannedQty });
                        }
                        if (productopstock.QRDispatchStatus == 2)
                        {
                            return Ok(new { StatusCode = 201, Message = "QRCode Scrapped!", QCVerifyId, QCId, TotalScannedQty });
                        }
                        productCode = _context.ProductDetails.Where(x => x.FitemId == productopstock.ProductId).Select(x => x.Code).FirstOrDefault();

                        productopstock.Verify = 1;
                        productopstock.GradeCode = value.ProductionQCVerifyChild.FirstOrDefault().GradeCode;
                        productopstock.ErrorCodeId = value.ProductionQCVerifyChild.FirstOrDefault().ErrorCodeId;
                        productopstock.VerifiedDate = DateTime.Now;
                        productopstock.VerifiedBy = value.UserId;

                        var existingQC = _context.ProductionQCVerifyMaster.FirstOrDefault(x => x.QCId == value.QCId && x.QCCompleteStatus == 0);

                        var lastqcchild = _context.ProductionQCVerifyChild.OrderBy(X => X.QCVerifyChildId).LastOrDefault();
                        long qcverifyChildId = (lastqcchild == null ? 0 : lastqcchild.QCVerifyChildId) + 1;
                        if (existingQC == null)
                        {
                            var lastqc = _context.ProductionQCVerifyMaster.OrderBy(X => X.QCVerifyId).LastOrDefault();
                            QCVerifyId = (lastqc == null ? 0 : lastqc.QCVerifyId) + 1;
                            value.QCVerifyId = QCVerifyId;
                            //value.QCId = QCId;
                            //value.QCId = value.QCId;
                            value.QCCompleteStatus = 0;
                            value.QCCompleteDate = DateTime.Now;
                            value.EntryDate = DateTime.Now;
                            if (DateTime.Now.Hour < 8)
                                value.QCDate = value.QCDate.AddDays(-1);
                            value.PressId = 1;
                            value.ProductionQCVerifyChild.FirstOrDefault().QCVerifyId = QCVerifyId;
                            value.ProductionQCVerifyChild.FirstOrDefault().QCVerifyChildId = qcverifyChildId;
                            value.ProductionQCVerifyChild.FirstOrDefault().Quantity = 1;
                            value.ProductionQCVerifyChild.FirstOrDefault().FitemId = productopstock.ProductId;
                            value.ProductionQCVerifyChild.FirstOrDefault().OrderMasterId = productopstock.OrderMasterId;
                            _context.ProductOpStockDetails.Update(productopstock);
                            _context.ProductionQCVerifyMaster.Add(value);
                        }
                        if (existingQC != null && existingQC.QCCompleteStatus == 0)
                        {
                            QCVerifyId = existingQC.QCVerifyId;
                            existingQC.Remarks = value.Remarks;
                            existingQC.UserId = value.UserId;
                            existingQC.SessionYear = value.SessionYear;
                            _context.ProductionQCVerifyMaster.Update(existingQC);
                            value.ProductionQCVerifyChild.FirstOrDefault().QCVerifyId = QCVerifyId;
                            value.ProductionQCVerifyChild.FirstOrDefault().QCVerifyChildId = qcverifyChildId;
                            value.ProductionQCVerifyChild.FirstOrDefault().Quantity = 1;
                            value.ProductionQCVerifyChild.FirstOrDefault().FitemId = productopstock.ProductId;
                            value.ProductionQCVerifyChild.FirstOrDefault().OrderMasterId = productopstock.OrderMasterId;
                            _context.ProductOpStockDetails.Update(productopstock);
                            _context.ProductionQCVerifyChild.Add(value.ProductionQCVerifyChild.FirstOrDefault());

                        }
                        _context.SaveChanges();
                        TotalScannedQty = _context.ProductionQCVerifyChild.Where(x => x.QCVerifyId == QCVerifyId).Sum(x => x.Quantity);
                        return Ok(new { StatusCode = 200, Message = "QR Code successfully verified! & Code : "+ productCode, QCVerifyId, QCId, TotalScannedQty });
                    }
                }
                else
                {
                    return Ok(new { StatusCode = 404, Message = "QR Code not found", QCVerifyId, QCId, TotalScannedQty });
                }
            }
            catch (Exception ex)
            {
                // Log the exception details (consider using a logging framework)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //[HttpGet]
        //[Route("GetNewQCId")]
        //public IActionResult GetNewQCId()
        //{
        //    long QCId = 0;
        //    try
        //    {
        //        QCId = NewQCId();
        //    }
        //    catch (Exception)
        //    {
        //    }
        //    return Ok(QCId);
        //}
        [HttpGet]
        [Route("GetNewQCId")]
        public IActionResult GetNewQCId()
        {
            ProductionQCVerifyMaster _oProductionQCVerifyMaster = new ProductionQCVerifyMaster();
            try
            {
                _oProductionQCVerifyMaster = NewQCId();
            }
            catch (Exception)
            {
            }
            return Ok(_oProductionQCVerifyMaster);
        }
        //[HttpGet]
        //[Route("GetRemarks")]
        //public IActionResult GetRemarks()
        //{
        //    long QCId = 0;
        //    string Remarks = "";
        //    try
        //    {
        //        QCId = NewQCId();
        //        var RunningQC = _context.ProductionQCVerifyMaster.Where(x => x.QCId == QCId).OrderBy(X => X.QCId).LastOrDefault();
        //        if (RunningQC != null)
        //        {
        //            Remarks = RunningQC.Remarks;
        //        }
        //    }
        //    catch (Exception)
        //    {

        //    }
        //    return Ok(Remarks);
        //}

        [HttpPost]
        [Route("QCVerifiedList")]
        public IActionResult QCVerifiedList([FromBody] ProductOpStockSearch _search)
        {
            try
            {
                IQueryable<ViewProductionQCVerifyMaster> query = _context.ViewProductionQCVerifyMaster;
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.QCDate >= (_search.DateFrom) && x.QCDate <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.QCDate == (_search.DateFrom));

                query = query.OrderByDescending(x => x.QCVerifyId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("UpdateQCStatus")]
        public IActionResult UpdateQCStatus([FromBody] ProductionQCVerifyMaster value)
        {
            try
            {
                //var existingQC= _context.ProductionQCVerifyMaster.Where(x => x.QCVerifyId == value.QCVerifyId && x.QCCompleteStatus == 0).FirstOrDefault();
                var existingQC = _context.ProductionQCVerifyMaster.Where(x => x.QCId == value.QCId && x.QCCompleteStatus == 0).FirstOrDefault();
                if (existingQC == null)
                {
                    return Ok(new { statusCode = 400, message = "Not Found" });
                }
                existingQC.QCCompleteStatus = 1;
                existingQC.QCCompleteDate = DateTime.Now;
                _context.ProductionQCVerifyMaster.Update(existingQC);
                _context.SaveChanges();
                return Ok(new { statusCode = 200, message = "Record Updated" });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("QRListAfterQC/{QCVerifyId}")]
        public IActionResult QRListAfterQC(long QCVerifyId)
        {
            try
            {
                return Ok((_context.ViewProductionQCVerifyDetails.Where(x => x.QCVerifyId == QCVerifyId)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("GetProductionReport")]
        public IActionResult GetProductionReport([FromBody] ProductOpStockSearch _osearch)
        {
            try
            {
                IQueryable<ViewProductionQCVerifyDetails> query = _context.ViewProductionQCVerifyDetails;
                if (!string.IsNullOrEmpty(_osearch.Press) && _osearch.Press != "-- Select --")
                    query = query.Where(x => x.Presss == _osearch.Press);
                //if (_osearch.PressId > 0)
                //    query = query.Where(x => x.PressId == _osearch.PressId);
                if (!string.IsNullOrEmpty(_osearch.LoadId))
                    query = query.Where(x => x.LoadId == _osearch.LoadId);
                //if (_osearch.LoadNo > 0)
                //    query = query.Where(x => x.LoadNo == _osearch.LoadNo);

                if (_osearch.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                if (_osearch.QCId > 0)
                    query = query.Where(x => x.QCId == _osearch.QCId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.QCDate.Date >= _osearch.DateFrom && x.QCDate.Date <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.QCDate.Date == _osearch.DateFrom);

                query = query.OrderByDescending(x => x.QCVerifyChildId);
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
                return BadRequest(new { error = ex.Message });
            }
        }

        [Route("RemoveQR")]
        [HttpPost]
        public IActionResult RemoveQR([FromBody] ProductionQCVerifyChild value)
        {
            try
            {
                if (value == null || string.IsNullOrEmpty(value.QRCode))
                {
                    return BadRequest(new { StatusCode = 400, message = "Invalid QR Code" });
                }
                var childRecord = _context.ProductionQCVerifyChild.FirstOrDefault(x => x.QRCode == value.QRCode);

                if (childRecord == null)
                {
                    return NotFound(new { StatusCode = 404, message = "QR Code not found" });
                }

                var checkrunningqc = _context.ProductionQCVerifyMaster.FirstOrDefault(x => x.QCVerifyId == childRecord.QCVerifyId && x.QCCompleteStatus == 0);
                if (checkrunningqc == null)
                {
                    return NotFound(new { StatusCode = 404, message = "QR does'nt belong to open QC." });
                }
                //Log Entry
                var logEntry = new ProductionQCVerifyLog
                {
                    QCVerifyMasterId = childRecord.QCVerifyId,
                    QRCode = value.QRCode,
                    ErrorCodeId = childRecord.ErrorCodeId,
                    GradeCode = childRecord.GradeCode,
                    QRCodeDeleteDateTime = DateTime.Now,
                    UserId = value.QCVerifyBy
                };
                _context.ProductionQCVerifyLog.Add(logEntry);
                _context.SaveChanges();
                // 
                var stockRecord = _context.ProductOpStockDetails.Where(x => x.QRCode == value.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                if (stockRecord != null)
                {
                    stockRecord.Verify = 0;
                    stockRecord.VerifiedBy = 0;
                    _context.ProductOpStockDetails.Update(stockRecord);
                }

                _context.ProductionQCVerifyChild.Remove(childRecord);
                _context.SaveChanges();

                var remainingChildRecords = _context.ProductionQCVerifyChild.Where(x => x.QCVerifyId == childRecord.QCVerifyId).ToList();

                if (!remainingChildRecords.Any())
                {
                    var masterRecord = _context.ProductionQCVerifyMaster.FirstOrDefault(x => x.QCVerifyId == childRecord.QCVerifyId && x.QCCompleteStatus == 0);

                    if (masterRecord != null)
                    {
                        _context.ProductionQCVerifyMaster.Remove(masterRecord);
                        _context.SaveChanges();
                    }
                }

                return Ok(new { StatusCode = 200, message = "QR Code deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, message = "An error occurred while processing your request" });
            }
        }

        [HttpPost]
        [Route("GetBalanceQRForQC")]
        public IActionResult GetBalanceQRForQC([FromBody] ProductOpStockSearch _osearch)
        {
            try
            {
                IQueryable<ViewBalanaceQRForQC> query = _context.ViewBalanaceQRForQC;

                if (_osearch.PressId > 0)
                    query = query.Where(x => x.PressId == _osearch.PressId);

                if (_osearch.LoadNo > 0)
                    query = query.Where(x => x.LoadNo == _osearch.LoadNo);

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                if (_osearch.PRDId > 0)
                    query = query.Where(x => x.PRDId == _osearch.PRDId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= _osearch.DateFrom && x.PlanDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.PlanDate == _osearch.DateFrom);

                query = query.OrderBy(x => x.PlanDate);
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
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        [Route("GetQCItemWise")]
        public IActionResult GetQCItemWise([FromBody] ProductOpStockSearch _search)
        {
            try
            {
                IQueryable<QC_ViewItemWise> query = _context.QC_ViewItemWise;
                if (!string.IsNullOrEmpty(_search.OrderNo))
                    query = query.Where(x => x.OrderNo.Contains(_search.OrderNo));
                //if (!string.IsNullOrEmpty(_search.Code))
                //    query = query.Where(x => x.Code.Contains(_search.Code));
                if (_search.BrandId > 0)
                    query = query.Where(x => x.BrandId == _search.BrandId);
                if (_search.QCId > 0)
                    query = query.Where(x => x.QCId == _search.QCId);
                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.FinishId > 0)
                    query = query.Where(x => x.FinishId == _search.FinishId);
                if (_search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _search.ThicknessId);

                if (_search.FitemId > 0)
                    query = query.Where(x => x.FitemId == _search.FitemId);
                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _search.MasterCode);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.EntryDate.Date >= (_search.DateFrom) && x.EntryDate.Date <= _search.DateTo);
                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.EntryDate.Date == (_search.DateFrom));

                query = query.OrderByDescending(x => x.QCVerifyId);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetQCIdList")]
        public IActionResult GetQCIdList()
        {
            try
            {
                object buyer;
                buyer = _context.ProductionQCVerifyMaster
                                        .OrderBy(c => c.QCId)
                                        .Select(x => new { Id = x.QCId, Value = x.QCId }).ToList();
                return Ok(buyer);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductSingleBarcodePrint/{productid}")]
        public IActionResult GetProductSingleBarcodePrint(long productid, String BatchNo, string qrcode)
        {
            try
            {
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails;
                if (!string.IsNullOrEmpty(BatchNo))
                    query = query.Where(x => x.BatchNo.Contains(BatchNo));
                if (productid > 0)
                {
                    query = query.Where(x => x.BatchNo.Contains(BatchNo) && x.ProductId == productid && x.QRCode == qrcode);
                }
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
        [Route("GetMultiBarcodePrint")]
        public IActionResult GetMultiBarcodePrint([FromBody] ProductOpStockSearch search)
        {
            try
            {
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails;
                if (search.MultipleQRCode.Count() > 0)
                    query = query.Where(x => search.MultipleQRCode.Contains(x.QRCode));
                query = query.OrderByDescending(x => x.SNo);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("UpdateQRStatus/{userid}")]
        public IActionResult UpdateQRStatus(string qrcode, int userid)
        {
            try
            {
                var message = "Record not found";
                var UpdateQRForScrap = _context.ProductOpStockDetails.Where(x => x.QRCode == qrcode).FirstOrDefault();
                if (UpdateQRForScrap == null)
                {
                    return Ok(message);
                }
                // Capture old status
                int oldStatus = UpdateQRForScrap.QRDispatchStatus;

                UpdateQRForScrap.QRDispatchStatus = 3;//0 for not dispatch , 1 for Dispatched ,2 for Issue to folder and 3 for Scrap

                // Log the change
                var log = new QRDispatchStatusLog
                {
                    SourceFrom = "UpdateQRStatus", // e.g., "FactoryStockUpdate"
                    QRCode = UpdateQRForScrap.QRCode,
                    OldQRDispatchStatus = oldStatus,
                    NewQRDispatchStatus = 3,
                    UserId = userid, // Set this from context or session
                    EntryDateTime = DateTime.Now
                };
                _context.QRDispatchStatusLog.Add(log);

                var logEntry = new QRScrapLog
                {
                    QRCode = qrcode,
                    ProductId = UpdateQRForScrap.ProductId,
                    QRScrapDateTime = DateTime.Now,
                    UserId = userid
                };
                _context.QRScrapLog.Add(logEntry);
                _context.ProductOpStockDetails.Update(UpdateQRForScrap);
                message = "QR Scrapped successfully.";
                _context.SaveChanges();
                return Ok(message);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetQCVerifyMasterDetails")]
        public IActionResult GetQCVerifyMasterDetails()
        {
            try
            {
                return Ok((_context.ProductionQCVerifyMaster.Where(x => x.QCCompleteStatus == 0)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetQCDetails/{QCId}")]
        public IActionResult GetQCDetails(long QCId)
        {
            try
            {
                return Ok((_context.ViewProductionQCVerifyMaster.Where(x => x.QCId == QCId && x.QCCompleteStatus == 0)).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetQRSingleBarcodePrint")]
        public IActionResult GetQRSingleBarcodePrint(string qrcode)
        {
            try
            {
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails;

                if (!string.IsNullOrEmpty(qrcode))
                    query = query.Where(x => x.QRCode == qrcode);

                query = query.OrderByDescending(x => x.SNo);
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet]
        [Route("GetProductGRNQRPrint/{productid}/{productGRNChildId}/{sourceofqr}")]
        public IActionResult GetProductGRNQRPrint(long productid, long productGRNChildId, int sourceofqr)
        {
            try
            {
                IQueryable<ViewProductOpStockDetails> query = _context.ViewProductOpStockDetails;


                if (productGRNChildId > 0)
                {
                    query = query.Where(x => x.SourceOfQR == sourceofqr && x.ProductId == productid && x.ProductionPlanChildId == productGRNChildId);
                }
                query = query.OrderBy(x => x.Delite).ThenByDescending(x => x.SNo);
                //query = query.OrderByDescending(x => x.SNo);
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetBackInStock/{QRCode}")]
        public IActionResult GetBackInStock(string QRCode)
        {
            try
            {
                var product = _context.ProductOpStockDetails
                                      .FirstOrDefault(x => x.QRCode == QRCode);

                if (product == null)
                {
                    return Ok("QR Code not found");
                }

                if (product.QRDispatchStatus == 0)
                {
                  
                    return Ok("This QR Code is already in stock.");
                }

              
                product.QRDispatchStatus = 0;
                _context.ProductOpStockDetails.Update(product);

            
                var log = new ProductOpStockLog
                {
                    BatchNo = product.BatchNo,
                    ProductId = product.ProductId,
                    RackId = product.RackId,
                    GradeCode = product.GradeCode,
                    QRCode = product.QRCode,
                    DeleteType = "BackInStock",
                    QRCodeDeleteDateTime = DateTime.Now,
                    UserId = 1, 
                    ReasonForDelete = "Moved back in stock from dispatch"
                };

                _context.ProductOpStockLog.Add(log);

                // 🔹 Step 5: Save both changes
                _context.SaveChanges();

                return Ok("QR Code moved back in stock.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Message = "An error occurred: " + ex.Message });
            }
        }



    }
}