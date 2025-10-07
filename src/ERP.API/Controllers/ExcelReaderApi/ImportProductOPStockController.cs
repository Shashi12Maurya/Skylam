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

namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportProductOPStockController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public ImportProductOPStockController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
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
        private long GenerateBatchSNo(string prefix)
        {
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
                //var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 10);
                var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 5);
                return qrCode;
            }
        }

        private long GetNewProductOPStockId()
        {
            var lastOPStock = _context.ProductOpStockDetails.OrderByDescending(x => x.ProductOpStockId).FirstOrDefault();
            return (lastOPStock?.ProductOpStockId ?? 0) + 1;
        }

        [HttpPost]
        [Route("PostDailyQCExcel")]
        public IActionResult PostDailyQCExcel([FromBody] List<ProductOpStockExcelModel> _lstProductOpStockExcelModel)
        {
            var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");
            APIPostResponse _OAPIPostResponse = new APIPostResponse();
            List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
            ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();
            try
            {
                //List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
                //ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();
                int row = 0;
                bool IsAllValid = true;
                long ProductOPStockId = 0;
                //APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_lstProductOpStockExcelModel == null || _lstProductOpStockExcelModel.Count() <= 0)
                {
                    _oExcelWarningClass = new ExcelWarningClass
                    {
                        Message = "No record in excel to upload. Please check file"
                    };
                    _lstExcelWarningClass.Add(_oExcelWarningClass);

                    _OAPIPostResponse.Message = "Empty Excel";
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Daily QC Excel";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return BadRequest(_OAPIPostResponse);
                }

                // Get the single LoadId from the Excel data
                var loadIdInExcel = _lstProductOpStockExcelModel.FirstOrDefault()?.LoadId;

                // Check if LoadId already exists in the database
                var existingLoadId = _context.ProductOpStockDetails
                    .AsNoTracking()
                    .Any(x => x.LoadId == loadIdInExcel);

                if (existingLoadId)
                {
                    _oExcelWarningClass = new ExcelWarningClass
                    {
                        Message = $"Voucher No {loadIdInExcel} already exists in the database."
                    };
                    _lstExcelWarningClass.Add(_oExcelWarningClass);

                    _OAPIPostResponse.Message = "Validation Fail";
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return BadRequest(_OAPIPostResponse);
                }

                // Load all product details to avoid querying inside the loop
                var allProductDetails = _context.ProductDetails
                    .AsNoTracking()
                    .ToDictionary(x => x.Code.ToUpper(), x => x.FitemId);

                List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
                ProductOPStockId = GetNewProductOPStockId();
               
                string prefix = "B";
                long BatchSNo = GenerateBatchSNo(prefix);
                // Generate a unique BatchNo
                string batchNo = prefix + string.Format("{0:000}", BatchSNo);

                var generatedQRCodes = new HashSet<string>();
                var qrprefix = "";
                foreach (var opstockdetails in _lstProductOpStockExcelModel)
                {
                    ProductOpStockDetails _oProductOpStockDetails = new ProductOpStockDetails();
                    _oProductOpStockDetails.ProductOpStockId = ProductOPStockId++;
                    row++;

                    if (!allProductDetails.ContainsKey(opstockdetails.Code.ToUpper()))
                    {
                        _oExcelWarningClass = new ExcelWarningClass
                        {
                            Message = $"Row {row}: Product {opstockdetails.Code} does not exist."
                        };
                        _lstExcelWarningClass.Add(_oExcelWarningClass);
                        IsAllValid = false;
                    }
                    else
                    {
                        _oProductOpStockDetails.ProductId = allProductDetails[opstockdetails.Code];
                        qrprefix = _context.ViewProductForList.Where(x => x.FitemId == _oProductOpStockDetails.ProductId).FirstOrDefault().QRPrefix;
                    }

                    string qrCode;
                    do
                    {
                        qrCode = factoryId.ToString()+qrprefix +GenerateUniqueQRCode() + batchNo;
                    }
                    while (generatedQRCodes.Contains(qrCode) );
                    //while (generatedQRCodes.Contains(qrCode) || _context.ProductOpStockDetails.AsNoTracking().Any(x => x.QRCode == qrCode));

                    generatedQRCodes.Add(qrCode);

                    _oProductOpStockDetails.RackId = 652; // PRDFloor
                    _oProductOpStockDetails.QRCode = qrCode;
                    _oProductOpStockDetails.ProductOpStockEntryDate = DateTime.Now.Date;
                    _oProductOpStockDetails.EntryDate = DateTime.Now;
                    _oProductOpStockDetails.SessionYear = opstockdetails.SessionYear;
                    _oProductOpStockDetails.UserId = opstockdetails.UserId;
                    _oProductOpStockDetails.Verify = 1;
                    _oProductOpStockDetails.Quantity = opstockdetails.Quantity;
                    _oProductOpStockDetails.BatchNo = batchNo;
                    _oProductOpStockDetails.GradeCode = opstockdetails.GradeCode;
                    _oProductOpStockDetails.PRDQR = opstockdetails.PRDQR;
                    _oProductOpStockDetails.Presss = opstockdetails.Presss;
                    _oProductOpStockDetails.LoadId = opstockdetails.LoadId;
                    _oProductOpStockDetails.Delite = opstockdetails.Dlite;
                    _oProductOpStockDetails.SNo = opstockdetails.SNo;
                    _oProductOpStockDetails.Reason = opstockdetails.Reason;
                    _oProductOpStockDetails.QRDispatchStatus = 0;
                    _oProductOpStockDetails.VerifiedBy = 0;
                    _oProductOpStockDetails.VerifiedDate = DateTime.Now;
                    _oProductOpStockDetails.ErrorCodeId = 0;
                    _oProductOpStockDetails.BatchSNo = BatchSNo;
                    _oProductOpStockDetails.BatchPrefix = prefix;
                    _oProductOpStockDetails.PRDId = 0;
                    _oProductOpStockDetails.SourceOfQR = 4;                    
                    _lstProductOpStockDetails.Add(_oProductOpStockDetails);
                }

                if (IsAllValid)
                {
                    //Use AddRange to insert all records at once
                    _context.ProductOpStockDetails.AddRange(_lstProductOpStockDetails);
                    _context.SaveChanges();

                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Product Opening Stock";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = "Validation Fail";
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    return BadRequest(_OAPIPostResponse);
                }
            }
            catch (Exception ex)
            {
                _oExcelWarningClass = new ExcelWarningClass
                {
                    Message = $"Validation Fail."
                };
                _lstExcelWarningClass.Add(_oExcelWarningClass);
                _OAPIPostResponse.Message = ex.Message;
                _OAPIPostResponse.Status = 400;
                _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                return BadRequest(_OAPIPostResponse);
                //return Ok(ex.InnerException);
            }
        }


        //[HttpPost]
        //[Route("PostDailyQCExcel")]
        //public IActionResult PostDailyQCExcel([FromBody] List<ProductOpStockExcelModel> _lstProductOpStockExcelModel)
        //{
        //    try
        //    {
        //        List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
        //        ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();

        //        int row = 0;
        //        bool IsAllValid = true;
        //        long ProductOPStockId = 0;
        //        APIPostResponse _OAPIPostResponse = new APIPostResponse();

        //        if (_lstProductOpStockExcelModel == null || _lstProductOpStockExcelModel.Count() <= 0)
        //        {
        //            _oExcelWarningClass = new ExcelWarningClass
        //            {
        //                Message = "No record in excel to upload. Please check file"
        //            };
        //            _lstExcelWarningClass.Add(_oExcelWarningClass);

        //            _OAPIPostResponse.Message = "Empty Excel";
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Daily QC Excel";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return BadRequest(_OAPIPostResponse);
        //        }

        //        // Get the single LoadId from the Excel data
        //        var loadIdInExcel = _lstProductOpStockExcelModel.FirstOrDefault()?.LoadId;

        //        // Check if LoadId already exists in the database
        //        var existingLoadId = _context.ProductOpStockDetails.Any(x => x.LoadId == loadIdInExcel);

        //        if (existingLoadId)
        //        {
        //            _oExcelWarningClass = new ExcelWarningClass
        //            {
        //                Message = $"Voucher No {loadIdInExcel} already exists in the database."
        //            };
        //            _lstExcelWarningClass.Add(_oExcelWarningClass);

        //            _OAPIPostResponse.Message = "Validation Fail";
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return BadRequest(_OAPIPostResponse);
        //        }

        //        List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
        //        ProductOPStockId = GetNewProductOPStockId();

        //        // Generate a unique BatchNo
        //        string batchNo = GenerateBatchNo();
        //        var generatedQRCodes = new HashSet<string>();

        //        foreach (var opstockdetails in _lstProductOpStockExcelModel)
        //        {

        //            ProductOpStockDetails _oProductOpStockDetails = new ProductOpStockDetails();
        //            _oProductOpStockDetails.ProductOpStockId = ProductOPStockId;
        //            row++;

        //            var productlist = _context.ProductDetails.ToList();
        //            var productDetails = _context.ProductDetails.FirstOrDefault(x => x.Code == opstockdetails.Code);
        //            if (productDetails == null)
        //            {
        //                _oExcelWarningClass = new ExcelWarningClass
        //                {
        //                    Message = $"Row {row}: Product {opstockdetails.Code} does not exist."
        //                };
        //                _lstExcelWarningClass.Add(_oExcelWarningClass);
        //                IsAllValid = false;
        //            }
        //            else
        //            {
        //                _oProductOpStockDetails.ProductId = productDetails.FitemId;
        //            }

        //            string qrCode;
        //            do
        //            {
        //                qrCode = GenerateUniqueQRCode();
        //            } while (generatedQRCodes.Contains(qrCode) || _context.ProductOpStockDetails.Any(x => x.QRCode == qrCode));

        //            generatedQRCodes.Add(qrCode);

        //            _oProductOpStockDetails.RackId = 652;//PRDFloor
        //            _oProductOpStockDetails.QRCode = qrCode;
        //            _oProductOpStockDetails.ProductOpStockEntryDate = DateTime.Now.Date;
        //            _oProductOpStockDetails.EntryDate = DateTime.Now;
        //            _oProductOpStockDetails.SessionYear = opstockdetails.SessionYear;
        //            _oProductOpStockDetails.UserId = opstockdetails.UserId;
        //            _oProductOpStockDetails.Verify = 1;
        //            _oProductOpStockDetails.Quantity = opstockdetails.Quantity;
        //            _oProductOpStockDetails.BatchNo = batchNo;
        //            _oProductOpStockDetails.GradeCode = opstockdetails.GradeCode;
        //            _oProductOpStockDetails.PRDQR = opstockdetails.PRDQR;
        //            _oProductOpStockDetails.Presss = opstockdetails.Presss;
        //            _oProductOpStockDetails.LoadId = opstockdetails.LoadId;
        //            _oProductOpStockDetails.Delite = opstockdetails.Dlite;
        //            _oProductOpStockDetails.SNo = opstockdetails.SNo;
        //            _oProductOpStockDetails.Reason = opstockdetails.Reason;
        //            _oProductOpStockDetails.QRDispatchStatus = 0;
        //            _lstProductOpStockDetails.Add(_oProductOpStockDetails);
        //            ProductOPStockId++;
        //        }
        //        if (IsAllValid)
        //        {
        //            _context.ProductOpStockDetails.AddRange(_lstProductOpStockDetails);
        //            _context.SaveChanges();
        //            _OAPIPostResponse.Message = "File Uploaded successfully!!";
        //            _OAPIPostResponse.Status = 200;
        //            _OAPIPostResponse.DocType = "Product Opening Stock";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return Ok(_OAPIPostResponse);
        //        }
        //        else
        //        {
        //            _OAPIPostResponse.Message = "Validation Fail";
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return BadRequest(_OAPIPostResponse);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[HttpPost]
        //[Route("PostProductOPStockExcel")]
        //public IActionResult PostProductOPStockExcel([FromBody] List<ProductOpStockExcelModel> _lstProductOpStockExcelModel)
        //{
        //    try
        //    {
        //        List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
        //        ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();

        //        int row = 0;
        //        bool IsAllValid = true;
        //        long ProductOPStockId = 0;
        //        APIPostResponse _OAPIPostResponse = new APIPostResponse();

        //        if (_lstProductOpStockExcelModel == null || _lstProductOpStockExcelModel.Count() <= 0)
        //        {
        //            _oExcelWarningClass = new ExcelWarningClass
        //            {
        //                Message = "No record in excel to upload. Please check file"
        //            };
        //            _lstExcelWarningClass.Add(_oExcelWarningClass);
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;

        //            _OAPIPostResponse.Message = "Empty Excel";
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Product Opening Stock";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            return BadRequest(_OAPIPostResponse);
        //        }

        //        List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
        //        ProductOPStockId = GetNewProductOPStockId();

        //        // Generate a unique BatchNo
        //        string prefix = "B";
        //        long BatchSNo = GenerateBatchSNo(prefix);
        //        // Generate a unique BatchNo
        //        string batchNo = prefix + string.Format("{0:000}", BatchSNo);

        //        string batchNo = GenerateBatchNo();
        //        var generatedQRCodes = new HashSet<string>();

        //        foreach (var opstockdetails in _lstProductOpStockExcelModel)
        //        {

        //            ProductOpStockDetails _oProductOpStockDetails = new ProductOpStockDetails();
        //            _oProductOpStockDetails.ProductOpStockId = ProductOPStockId;
        //            row++;

        //            var productlist = _context.ProductDetails.ToList();
        //            var productDetails = _context.ProductDetails.FirstOrDefault(x => x.Code == opstockdetails.Code);
        //            if (productDetails == null)
        //            {
        //                _oExcelWarningClass = new ExcelWarningClass
        //                {
        //                    Message = $"Row {row}: Product {opstockdetails.Code} does not exist."
        //                };
        //                _lstExcelWarningClass.Add(_oExcelWarningClass);
        //                IsAllValid = false;
        //            }
        //            else
        //            {
        //                _oProductOpStockDetails.ProductId = productDetails.FitemId;
        //            }

        //            string qrCode = "NA"; // For LINER Sheets
        //            //do
        //            //{
        //            //    qrCode = GenerateUniqueQRCode();
        //            //} while (generatedQRCodes.Contains(qrCode) || _context.ProductOpStockDetails.Any(x => x.QRCode == qrCode));

        //            //generatedQRCodes.Add(qrCode);

        //            _oProductOpStockDetails.RackId = 651; //for BSR01/1 rack
        //            _oProductOpStockDetails.QRCode = qrCode;
        //            _oProductOpStockDetails.ProductOpStockEntryDate = DateTime.Now.Date;
        //            _oProductOpStockDetails.EntryDate = DateTime.Now;
        //            _oProductOpStockDetails.SessionYear = opstockdetails.SessionYear;
        //            _oProductOpStockDetails.UserId = opstockdetails.UserId;
        //            _oProductOpStockDetails.Verify = 1;
        //            _oProductOpStockDetails.Quantity = opstockdetails.Quantity;
        //            _oProductOpStockDetails.BatchNo = batchNo;
        //            _oProductOpStockDetails.GradeCode = opstockdetails.GradeCode;
        //            _oProductOpStockDetails.PRDQR = opstockdetails.PRDQR;
        //            _oProductOpStockDetails.Presss = opstockdetails.Presss;
        //            _oProductOpStockDetails.LoadId = opstockdetails.LoadId;
        //            _oProductOpStockDetails.Delite = opstockdetails.Dlite;
        //            _oProductOpStockDetails.SNo = opstockdetails.SNo;
        //            _oProductOpStockDetails.Reason = opstockdetails.Reason;
        //            _oProductOpStockDetails.QRDispatchStatus = 0;
        //            _lstProductOpStockDetails.Add(_oProductOpStockDetails);
        //            ProductOPStockId++;
        //        }
        //        if (IsAllValid)
        //        {
        //            _context.ProductOpStockDetails.AddRange(_lstProductOpStockDetails);
        //            _context.SaveChanges();
        //            _OAPIPostResponse.Message = "File Uploaded successfully!!";
        //            _OAPIPostResponse.Status = 200;
        //            _OAPIPostResponse.DocType = "Product Opening Stock";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return Ok(_OAPIPostResponse);
        //        }
        //        else
        //        {
        //            _OAPIPostResponse.Message = "Validation Fail";
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
        //            return BadRequest(_OAPIPostResponse);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

    }
}
