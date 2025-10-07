using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace FolderPacking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FolderPackingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly IConfiguration _configuration;
        public FolderPackingController(IMemoryCache memoryCache, DBContext context,IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }
        [HttpGet("GetNextCartonNo")]
        public async Task<string> GetNextCartonNo()
        {
            var lastCarton = await _context.FolderCartonMaster
                .OrderByDescending(x => x.CartonId)
                .FirstOrDefaultAsync();

            string nextCartonNo = lastCarton == null
                ? "CARTON-0001"
                : "CARTON-" + (int.Parse(lastCarton.CartonNo.Split('-')[1]) + 1).ToString("D4");

            return nextCartonNo;
        }

        [HttpGet("GetNextCartonSNo")]
        public async Task<long> GetNextCartonSNo()
        {
            var lastCarton = await _context.FolderCartonMaster
                .OrderByDescending(x => x.CartonSNo)
                .FirstOrDefaultAsync();

            long nextSNo = lastCarton == null ? 1 : lastCarton.CartonSNo + 1;
            return nextSNo;
        }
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
                var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 5);
                return qrCode;
            }
        }
        [HttpPost("PostFolderPacking")]
        public async Task<ActionResult<long>> PostFolderPacking([FromBody] FolderCartonMaster master)
        {
            if (master == null || master.FolderCartonChild == null || !master.FolderCartonChild.Any())
                return Ok(new { CartonId = 0, message = "Invalid data." });
                //return BadRequest("Invalid data.");


            // Prevent duplicate CartonNo
            var existingCartonNo = await _context.FolderCartonMaster
                .AnyAsync(x => x.CartonNo == master.CartonNo);
            if (existingCartonNo)
                return Ok(new { CartonId = 0, message = "Duplicate Carton Number." });
                //return BadRequest("Duplicate Carton Number.");

            // Check for duplicate QR codes in DB
            var incomingQRCodes = master.FolderCartonChild.Select(c => c.QRCode).ToList();
            var duplicateQRCodes = await _context.FolderCartonChild
                .Where(c => incomingQRCodes.Contains(c.QRCode))
                .Select(c => c.QRCode)
                .ToListAsync();

            if (duplicateQRCodes.Any())
                return Ok(new {CartonId =0,message = "Duplicate QR Codes found: " + string.Join(", ", duplicateQRCodes)});
            //return BadRequest("Duplicate QR Codes found: " + string.Join(", ", duplicateQRCodes));
            
            // ✅ Check if QR codes exist in ProductOpStock table
            var validQRCodes = await _context.ProductOpStockDetails
                .Where(x => incomingQRCodes.Contains(x.QRCode))
                .Select(x => x.QRCode)
                .ToListAsync();

            var invalidQRCodes = incomingQRCodes.Except(validQRCodes).ToList();
            if (invalidQRCodes.Any())
                return Ok(new { CartonId = 0, message = "Invalid QR Codes"});


            // Generate next CartonId
            long nextCartonId = await _context.FolderCartonMaster
                .OrderByDescending(x => x.CartonId)
                .Select(x => x.CartonId)
                .FirstOrDefaultAsync() + 1;

            master.CartonId = nextCartonId;
            master.CartonNo = await GetNextCartonNo();
            master.CartonSNo = await GetNextCartonSNo();

            long ProductId = 0;
            // Prepare and add child records
            long nextDetailId = await _context.FolderCartonChild
                .OrderByDescending(x => x.CartonChildId)
                .Select(x => x.CartonChildId)
                .FirstOrDefaultAsync() + 1;

            foreach (FolderCartonChild qr in master.FolderCartonChild)
            {
                qr.CartonChildId = nextDetailId++;
                qr.CartonId = master.CartonId;

                // Update QRDispatchStatus to 4
                var qrRecord = await _context.ProductOpStockDetails.FirstOrDefaultAsync(x => x.QRCode == qr.QRCode);

                if (qrRecord != null)
                {
                    qrRecord.QRDispatchStatus = 4; // ready for dispatch not dispatch (dispatch complete carton)
                    ProductId=qrRecord.ProductId;
                    _context.ProductOpStockDetails.Update(qrRecord);
                }
                _context.FolderCartonChild.Add(qr);
            }

            _context.FolderCartonMaster.Add(master);

            var qrprefix = _context.ViewProductForList.Where(x => x.FitemId == ProductId).FirstOrDefault().QRPrefix; //"F";// _context.ViewProductForList.Where(x => x.FitemId == value.ProductId).FirstOrDefault().QRPrefix;
            string prefix = "P";
            long BatchSNo = GenerateBatchSNo(prefix);
            // Generate a unique BatchNo
            string batchNo = prefix + string.Format("{0:000}", BatchSNo);
            var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");
            var generatedQRCodes = new HashSet<string>();
            string qrCode;
            do
            {
                qrCode = factoryId.ToString() + qrprefix + GenerateUniqueQRCode() + batchNo;
            }
            while (generatedQRCodes.Contains(qrCode));
            List<ProductOpStockDetails> _lstproductOpStockDetails = new List<ProductOpStockDetails>();
            var lastOpStock = _context.ProductOpStockDetails.OrderBy(x => x.ProductOpStockId).LastOrDefault();
            long ProductOpStockId = (lastOpStock == null ? 0 : lastOpStock.ProductOpStockId);
            var stock = new ProductOpStockDetails
            {
                ProductOpStockId = ++ProductOpStockId,
                ProductId = ProductId,
                RackId = 1,
                QRCode = qrCode,
                ProductOpStockEntryDate = DateTime.Now.Date,
                EntryDate = DateTime.Now,
                SessionYear = master.SessionYear,
                UserId = master.UserId,
                Verify = 1,
                Quantity = 1,
                BatchNo = batchNo,
                GradeCode = "A",
                PRDQR = "NA",
                Presss = "NA",
                LoadId = "Folder Packing",
                Delite = 0,
                SNo = 1,
                Reason = "",
                QRDispatchStatus = 0,
                VerifiedBy = master.UserId,
                VerifiedDate = DateTime.Now,
                ErrorCodeId = 0,
                BatchSNo = BatchSNo,
                BatchPrefix = prefix,
                PRDId = master.CartonId,//carton Id
                SourceOfQR = 9,//9 for folder packing
                OrderMasterId = 0,
                ProductionPlanChildId = 0
            };
            _lstproductOpStockDetails.Add(stock);
            _context.ProductOpStockDetails.AddRange(_lstproductOpStockDetails);
            await _context.SaveChangesAsync();      

            //return Ok(master.CartonId);
            return Ok(new
            {
                CartonId = master.CartonId,
                message = "Carton saved successfully!"
            });
        }

        //[HttpGet]
        //[Route("CheckDuplicateQR/{QRCode}")]
        //public IActionResult CheckDuplicateOrder(string QRCode)
        //{
        //    try
        //    {
        //        // 1. Check if QR exists in the valid QR list
        //        bool isValid = _context.ProductOpStockDetails.Any(x => x.QRCode == QRCode);
        //        if (!isValid)
        //            return Ok(-1); // ❌ Invalid QR Code

        //        // 2. Check if QR already used
        //        bool isDuplicate = _context.FolderCartonChild.Any(x => x.QRCode == QRCode);
        //        return Ok(isDuplicate ? 1 : 0); // 1 = duplicate, 0 = valid
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, -1);
        //    }
        //}
        [HttpGet]
        [Route("CheckDuplicateQR/{QRCode}")]
        public IActionResult CheckDuplicateOrder(string QRCode)
        {
            try
            {
                // 1. Check if QR exists in the valid product list
                var validQR = _context.ProductOpStockDetails
                                      .FirstOrDefault(x => x.QRCode == QRCode);

                if (validQR == null)
                    return Ok(-1); // ❌ Invalid QR Code (not found in valid list)

                // 2. Check if QR is already used
                bool isDuplicate = _context.FolderCartonChild
                                           .Any(x => x.QRCode == QRCode);

                if (isDuplicate)
                    return Ok(-2); // ❌ QR Code already used

                // 3. Return FItemId (valid and not used)
                return Ok(validQR.ProductId); // ✅ Valid QR, not used
            }
            catch (Exception ex)
            {
                return StatusCode(500, -1); // ❌ Server error
            }
        }

        [HttpGet]
        [Route("GetCartonNoList")]
        public IActionResult GetCartonNoList()
        {
            try
            {
                var cartonList = _context.FolderCartonMaster
                                        .OrderBy(c => c.CartonNo)
                                        .Select(x => new { Id = x.CartonId, Value = x.CartonNo })
                                        .ToList();

                return Ok(cartonList);
            }
            catch (Exception ex)
            {

                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("FolderPackingList")]
        public IActionResult FolderPackingList([FromBody] FolderPackingSearch _osearch)
        {
            try
            {

                IQueryable<ViewFolderCartonMaster> query = _context.ViewFolderCartonMaster;
                if (_osearch.FitemId > 0)
                    query = query.Where(x => x.ProductId == _osearch.FitemId);

                if (_osearch.CartonId > 0)
                    query = query.Where(x => x.CartonId == _osearch.CartonId);
                if (_osearch.UserId > 0)
                    query = query.Where(x => x.UserId == _osearch.UserId);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.EntryDate.Date >= (_osearch.DateFrom) && x.EntryDate.Date <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.EntryDate.Date == (_osearch.DateFrom));

                query = query.OrderBy(x => x.CartonNo);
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
        [Route("GetFolderPackingMultiBarcodePrint/{CartonId}")]
        public IActionResult GetFolderPackingMultiBarcodePrint(long CartonId)
        {
            try
            {
                IQueryable<ViewFolderCartonForPrint> query = _context.ViewFolderCartonForPrint.Where(x => x.CartonId == CartonId);
                query = query.OrderByDescending(x => x.CartonChildId);
                var result = query.ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
