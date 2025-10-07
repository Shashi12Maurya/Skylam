using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductGRNController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        IConfiguration _configuration;
        public ProductGRNController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        //START Product GRN

        [Route("GetNewProductGRNNO")]
        public IActionResult GetNewProductGRNNO()
        {
            try
            {
                string session = API.Helper.Create_Session();
                long Serial = 0;
                var FirstRecord = _context.ProductGRNMaster.OrderBy(x => x.ProductGRNId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "ProductGRN").FirstOrDefault();

                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.ProductGRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.ProductGRNSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.ProductGRNSNo) + 1;
                }

                String DisplayString = FormSettings.Prefix + "/" + session + "/";
                switch (FormSettings.NoOfDigits)
                {
                    case 3:
                        DisplayString += string.Format("{0:000}", Serial);
                        break;
                    case 4:
                        DisplayString += string.Format("{0:0000}", Serial);
                        break;
                    case 5:
                        DisplayString += string.Format("{0:00000}", Serial);
                        break;
                    default:
                        break;
                }
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private long GetNewProductGRNSNO()
        {
            string session = API.Helper.Create_Session();
            long Serial = 0;
            var FirstRecord = _context.ProductGRNMaster.OrderBy(x => x.ProductGRNId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "ProductGRN").FirstOrDefault();
                Serial = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.ProductGRNMaster.Where(x => x.SessionYear == session).OrderBy(x => x.ProductGRNSNo).LastOrDefault();
                Serial = (LastRecord == null ? 1000 : LastRecord.ProductGRNSNo) + 1;
            }
            return Serial;
        }

        [HttpPost]
        [Route("GetPONoListAgainstDate")]
        public IActionResult GetPONoListAgainstDate([FromBody] ProductGRNSearch search)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.ViewProductPOForProductGRN.Where(x => x.SupplierId == search.SupplierId && x.ProductPODate <= search.GRNDateTo)
                                         .OrderBy(x => x.ProductPOId)
                                         .Select(x => new { Id = x.ProductPOId, Value = x.ProductPONo }).Distinct().ToList();
                return Ok(PoNoList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetMultiPOChildRecord")]
        public IActionResult GetMultiPOChildRecord(long[] poids)
        {
            try
            {
                var pochildrecord = _context.ViewProductPOForProductGRN.Where(x => poids.Contains(x.ProductPOId)).OrderBy(x => x.ProductPOChildId).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductGRNMaster value)
        {
            try
            {
                long productgrnid = 0;
                var lastGRN = _context.ProductGRNMaster.OrderBy(x => x.ProductGRNId).LastOrDefault();
                productgrnid = (lastGRN == null ? 0 : lastGRN.ProductGRNId) + 1;

                long grnChildId = 0;
                var lastGrnChild = _context.ProductGRNChild.OrderBy(x => x.ProductGRNChildId).LastOrDefault();
                grnChildId = (lastGrnChild == null ? 0 : lastGrnChild.ProductGRNChildId) + 1;

                foreach (ProductGRNChild grnchild in value.ProductGRNChild)
                {
                    grnchild.ProductGRNId = productgrnid;
                    grnchild.ProductGRNChildId = grnChildId;
                    grnChildId++;
                }

                value.ProductGRNId = productgrnid;
                value.ProductGRNSNo = GetNewProductGRNSNO();
                _context.ProductGRNMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductGRNList")]
        public IActionResult GetProductGRNList([FromBody] ProductGRNSearch _search)
        {
            try
            {
                IQueryable<ViewProductGRNList> query = _context.ViewProductGRNList;
                if (_search.BranchId > 0)
                    query = query.Where(x => x.BranchId == _search.BranchId);
                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierId);
                if (_search.FItemCategory_ID > 0)
                    query = query.Where(x => x.MasterBelongTo == _search.FItemCategory_ID); 
                if (_search.FItemSubCategory_ID > 0)
                    query = query.Where(x => x.BelongTo == _search.FItemSubCategory_ID);
                if (_search.FItemId > 0)
                    query = query.Where(x => x.FItemId == _search.FItemId);
                if (!string.IsNullOrEmpty(_search.ProductGRNNo))
                    query = query.Where(x => x.ProductGRNNo.Contains(_search.ProductGRNNo));
                if (!string.IsNullOrEmpty(_search.ChallanNo))
                    query = query.Where(x => x.ChallanNo.Contains(_search.ChallanNo));
                if (!string.IsNullOrEmpty(_search.BillNo))
                    query = query.Where(x => x.BillNo.Contains(_search.BillNo));
                if (!string.IsNullOrEmpty(_search.ProductPONo))
                    query = query.Where(x => x.ProductPONo.Contains(_search.ProductPONo));
                if (!string.IsNullOrEmpty(_search.ProductName))
                    query = query.Where(x => x.Name.Contains(_search.ProductName));
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 1)
                    query = query.Where(x => x.ProductGRNDate >= (_search.GRNDateFrom) && x.ProductGRNDate <= _search.GRNDateTo);
                if (_search.ChkGRNDateFromInt == 1 && _search.ChkGRNDateToInt == 0)
                    query = query.Where(x => x.ProductGRNDate == (_search.GRNDateFrom));

                query = query.OrderByDescending(x => x.ProductGRNId).ThenBy(x => x.SNo);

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
        [Route("GetProductPOChildDetails/{ProductGRNChildId}")]
        public IActionResult GetProductPOChildDetails(int ProductGRNChildId)
        {
            try
            {
                return Ok(_context.ViewProductGRNList.Where(x => x.ProductGRNChildId == ProductGRNChildId).OrderBy(x => x.ProductGRNChildId).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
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
        [HttpGet]
        [Route("GetNewProductGRNQRLogId")]
        public long GetNewProductGRNQRLogId()
        {
            long NewProductGRNQRLogId = 0;
            var lastOpStock = _context.ProductGRNQRLog.OrderBy(x => x.ProductGRNQRLogId).LastOrDefault();
            NewProductGRNQRLogId = (lastOpStock == null ? 0 : lastOpStock.ProductGRNQRLogId) + 1;
            return NewProductGRNQRLogId;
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
        [HttpPost]
        [Route("PostQR")]
        public IActionResult PostQR([FromBody] ProductGRNQRLog value)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");

             
                string qrprefix = _context.ViewProductForList
                                          .Where(x => x.FitemId == value.FItemId)
                                          .Select(x => x.QRPrefix)
                                          .FirstOrDefault() ?? "G";

                string prefix = "G";
                long batchSNo = GenerateBatchSNo(prefix);
                string batchNo = prefix + string.Format("{0:000}", batchSNo);

                var generatedQRCodes = new HashSet<string>();
                List<ProductOpStockDetails> productOpStockList = new List<ProductOpStockDetails>();
                long ProductOpStockId = GetNewProductOpStockId();
                long ProductGRNQRLogId = GetNewProductGRNQRLogId();
                value.ProductGRNQRLogId = ProductGRNQRLogId;
                _context.ProductGRNQRLog.Add(value);
                _context.SaveChanges();

                for (int i = 0; i < value.GRNQty; i++)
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
                        ProductOpStockId = ProductOpStockId + i,
                        ProductId = value.FItemId,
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
                        PRDQR = qrCode,
                        Presss = "",
                        LoadId = "GRN List",
                        Delite = 0,
                        SNo = i + 1,
                        Reason = "",
                        QRDispatchStatus = 0,
                        VerifiedBy = 0,
                        VerifiedDate = DateTime.Now,
                        ErrorCodeId = 0,
                        BatchSNo = batchSNo,
                        BatchPrefix = prefix,
                        PRDId = value.ProductGRNId,
                        SourceOfQR = 8,
                        OrderMasterId = 0,
                        ProductionPlanChildId = value.ProductGRNChildId,
                    };

                    productOpStockList.Add(stock);
                }

                _context.ProductOpStockDetails.AddRange(productOpStockList);
                _context.SaveChanges();
                return Ok("QR generated successfully.");

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }


        [HttpGet]
        [Route("GetQRCodeDetails/{productGRNChildId}")]
        public IActionResult GetQRCodeDetails(long productGRNChildId)
        {
            try
            {
                var result = _context.ViewProductOpStockDetails
                    .Where(x => x.ProductionPlanChildId == productGRNChildId
                             && x.SourceOfQR == 8) 
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpDelete]
        [Route("DeleteProductGRN/{id}")]
        public IActionResult DeleteProductGRN(long id)
        {
            try
            {
                var existing = _context.ProductGRNMaster
                    .Where(x => x.ProductGRNId == id)
                    .Include(x => x.ProductGRNChild)
                    .FirstOrDefault();

                if (existing == null)
                    return Ok("Not Found");

                var checkOpStock = _context.ProductOpStockDetails
                                   .Where(x => x.PRDId == id && x.SourceOfQR == 8)
                                   .ToList();

                if (checkOpStock.Any(x => x.QRDispatchStatus == 1))
                {
                    return Ok("Delete Not Allowed QR already dispatched.");
                }

                var delMaster = new DelLog_ProductGRNMaster
                {
                    ProductGRNId = existing.ProductGRNId,
                    SupplierId = existing.SupplierId,
                    ProductGRNSNo = existing.ProductGRNSNo,
                    ProductGRNNo = existing.ProductGRNNo,
                    ProductGRNDate = existing.ProductGRNDate,
                    BillNo = existing.BillNo,
                    ChallanNo = existing.ChallanNo,
                    VehicleNo = existing.VehicleNo,
                    DriverName = existing.DriverName,
                    Remark = existing.Remark,
                    TotalQty = existing.TotalQty,
                    TotalAmount = existing.TotalAmount,
                    EntryDate = existing.EntryDate,
                    SessionYear = existing.SessionYear,
                    UserId = existing.UserId,
                    GrandTotal = existing.GrandTotal,
                    ReferenceNumber = existing.ReferenceNumber,
                    BranchId = existing.BranchId,
                    BillDate = existing.BillDate,
                    ChallanDate = existing.ChallanDate,
                    TotalCGSTAmt = existing.TotalCGSTAmt,
                    TotalSGSTAmt = existing.TotalSGSTAmt,
                    TotalIGSTAmt = existing.TotalIGSTAmt,
                    TotalTaxAmt = existing.TotalTaxAmt,
                    TotalAmtAfterTax = existing.TotalAmtAfterTax,
                    DelUserId = existing.UserId,
                    DelDate = DateTime.Now
                };

                List<DelLog_ProductGRNChild> delChilds = new List<DelLog_ProductGRNChild>();
                foreach (var ch in existing.ProductGRNChild)
                {
                    delChilds.Add(new DelLog_ProductGRNChild
                    {
                        ProductGRNChildId = ch.ProductGRNChildId,
                        ProductGRNId = ch.ProductGRNId,
                        ProductPOChildId = ch.ProductPOChildId,
                        GRNQty = ch.GRNQty,
                        SNo = ch.SNo,
                        Rate = ch.Rate,
                        Amount = ch.Amount,
                        FItemId = ch.FItemId,
                        TaxId = ch.TaxId,
                        IGSTPer = ch.IGSTPer,
                        IGSTAmt = ch.IGSTAmt,
                        CGSTPer = ch.CGSTPer,
                        CGSTAmt = ch.CGSTAmt,
                        SGSTPer = ch.SGSTPer,
                        SGSTAmt = ch.SGSTAmt,
                        AmtAfterTax = ch.AmtAfterTax,
                        SizeId = ch.SizeId,
                        ColorId = ch.ColorId,
                        DelUserId = existing.UserId,
                        DelDate = DateTime.Now
                    });
                }

                List<DelLog_ProductGRNQR> delQrLogs = new List<DelLog_ProductGRNQR>();
                foreach (var qr in checkOpStock)
                {
                    delQrLogs.Add(new DelLog_ProductGRNQR
                    {
                        ProductOpStockId = qr.ProductOpStockId,
                        ProductId = qr.ProductId,
                        RackId = qr.RackId,
                        QRCode = qr.QRCode,
                        ProductOpStockEntryDate = qr.ProductOpStockEntryDate,
                        EntryDate = qr.EntryDate,
                        SessionYear = qr.SessionYear,
                        UserId = qr.UserId,
                        Verify = qr.Verify,
                        Quantity = qr.Quantity,
                        BatchNo = qr.BatchNo,
                        GradeCode = qr.GradeCode,
                        PRDQR = qr.PRDQR,
                        Presss = qr.Presss,
                        LoadId = qr.LoadId,
                        Delite = qr.Delite,
                        SNo = qr.SNo,
                        Reason = qr.Reason,
                        QRDispatchStatus = qr.QRDispatchStatus,
                        VerifiedBy = qr.VerifiedBy,
                        VerifiedDate = qr.VerifiedDate,
                        ErrorCodeId = qr.ErrorCodeId,
                        BatchSNo = qr.BatchSNo,
                        BatchPrefix = qr.BatchPrefix,
                        PRDId = qr.PRDId,
                        SourceOfQR = qr.SourceOfQR,
                        OrderMasterId = qr.OrderMasterId,
                        ProductionPlanChildId = qr.ProductionPlanChildId,
                        DelUserId = existing.UserId,
                        DelDate = DateTime.Now
                    });
                }

                _context.DelLog_ProductGRNMaster.Add(delMaster);
                _context.DelLog_ProductGRNChild.AddRange(delChilds);
                _context.DelLog_ProductGRNQR.AddRange(delQrLogs);
                _context.ProductOpStockDetails.RemoveRange(checkOpStock);
                _context.ProductGRNChild.RemoveRange(existing.ProductGRNChild);
                _context.ProductGRNMaster.Remove(existing);

                _context.SaveChanges();
                return Ok("Record Deleted");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }




    }
}
