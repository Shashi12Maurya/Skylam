using ERP.Api;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ERP.Api.Helper;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductBrandChangeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public ProductBrandChangeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        public long GetNewProductBrandChangeId()
        {
            long ProductBrandChangeId = 0;
            var lastProductBrandChangeId = _context.ProductBrandChange.OrderBy(x => x.ProductBrandChangeId).LastOrDefault();
            ProductBrandChangeId = (lastProductBrandChangeId == null ? 0 : lastProductBrandChangeId.ProductBrandChangeId) + 1;
            return ProductBrandChangeId;
        }

        //[HttpPost]
        //public IActionResult Post([FromBody] ProductBrandChange value)
        //{
        //    try
        //    {
        //        long ProductBrandChangeId = GetNewProductBrandChangeId();
        //        value.ProductBrandChangeId = ProductBrandChangeId;
        //        if (value.FromProductId == 0 && value.QRCode != "-")
        //        {
        //            var QRDetails = _context.ProductOpStockDetails.Where(x => x.QRCode == value.QRCode).FirstOrDefault();
        //            if(QRDetails == null)
        //            {
        //                return Ok("Invalid QR!");
        //            }
        //            var validateDuplicate = _context.ProductBrandChange.Where(x => x.QRCode == value.QRCode).FirstOrDefault();
        //            if(validateDuplicate != null)
        //            {
        //                return Ok("QR Already Scanned");
        //            }

        //            value.FromProductId =  QRDetails.ProductId;
        //            //value.FromProductId = value.ToProductId;
        //            value.NumberOfSheet = 1;
        //            value.GradeCode = QRDetails.GradeCode;

        //            QRDetails.ProductId = value.ToProductId;
        //        }                                
        //        _context.ProductBrandChange.Add(value);
        //        _context.SaveChanges();
        //        return Ok("Brand Change Successfully!");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        public IActionResult Post([FromBody] ProductBrandChange value)
        {
            try
            {
                long ProductBrandChangeId = GetNewProductBrandChangeId();
                value.ProductBrandChangeId = ProductBrandChangeId;

                _context.ProductBrandChange.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(int value)
        {
            try
            {

                var existing = _context.ProductBrandChange.Where(x => x.NumberOfSheet == value).FirstOrDefault<ProductBrandChange>();
                if (existing != null)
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
        [HttpGet]
        [Route("GetProductCodeandNameList")]
        public IActionResult GetProductCodeandNameList()
        {
            try
            {
                object productcodeandnamelist;
                productcodeandnamelist = _context.ProductDetails
                                    .OrderBy(c => c.Code)
                                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcodeandnamelist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetProductBrandList")]
        public IActionResult GetProductBrandList()
        {
            try
            {
                object productcodeandnamelist;
                productcodeandnamelist = _context.ProductDetails
                                    .OrderBy(c => c.Name)
                                    .Select(x => new { Id = x.FitemId, Value = x.Name }).ToList();
                return Ok(productcodeandnamelist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ProductBrandeChangeList")]
        public IActionResult ProductBrandeChangeList([FromBody] ProductBrandChangeSearch _search)
        {
            try
            {
                IQueryable<ViewProductBrandChange> query = _context.ViewProductBrandChange;

                if (_search.ProductBrandChangeId > 0)
                    query = query.Where(x => x.ProductBrandChangeId == _search.ProductBrandChangeId);

                if (_search.FromProductId > 0)
                    query = query.Where(x => x.FromProductId == _search.FromProductId);

                if (_search.ToProductId > 0)
                    query = query.Where(x => x.ToProductId == _search.ToProductId);

                if (!string.IsNullOrEmpty(_search.QRCode))
                    query = query.Where(x => x.QRCode.Contains(_search.QRCode));

                if (_search.UserId > 0)
                    query = query.Where(x => x.UserId == _search.UserId);
                               
                if (!string.IsNullOrEmpty(_search.GradeCode) && _search.GradeCode != "-- Select --")
                    query = query.Where(x => x.GradeCode.Contains(_search.GradeCode));

                if (_search.ChkEntryDateFromInt == 1 && _search.ChkEntryDateToInt == 1)
                    query = query.Where(x => x.EntryDate.Date >= (_search.EntryDateFrom) && x.EntryDate.Date <= _search.EntryDateTo);

                if (_search.ChkEntryDateFromInt == 1 && _search.ChkEntryDateToInt == 0)
                    query = query.Where(x => x.EntryDate.Date == (_search.EntryDateFrom));

                query = query.OrderByDescending(x => x.ProductBrandChangeId);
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
        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingDepartment = _context.ProductBrandChange.Where(x => x.ProductBrandChangeId == id).FirstOrDefault<ProductBrandChange>();
                if (existingDepartment != null)
                {
                    _context.ProductBrandChange.Remove(existingDepartment);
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
        [Route("GetProductBrandChangeDetails/{FitemId}")]
        public IActionResult GetProductBrandChangeDetails(string GradeCode,long FitemId)
        {
            try
            {
                return Ok(_context.ViewProductStock.Where(x => x.FitemId == FitemId && x.GradeCode == GradeCode).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("PostBrandChangeByQR")]
        //public IActionResult PostBrandChangeByQR([FromBody] ProductBrandChange value)
        //{
        //    try
        //    {
        //        long ProductBrandChangeId = GetNewProductBrandChangeId();
        //        value.ProductBrandChangeId = ProductBrandChangeId;
        //        if (value.FromProductId == 0 && value.QRCode != "-")
        //        {
        //            var QRDetails = _context.ProductOpStockDetails.Where(x => x.QRCode == value.QRCode).FirstOrDefault();
        //            if (QRDetails == null)
        //            {
        //                return Ok(new { StatusCode = 201, message = "Invalid QR!" });
        //            }
        //            var validateDuplicate = _context.ProductBrandChange.Where(x => x.QRCode == value.QRCode).FirstOrDefault();
        //            if (validateDuplicate != null)
        //            {
        //                return Ok(new { StatusCode = 201, message = "QR Already Scanned!" });
        //            }
        //            value.FromProductId = QRDetails.ProductId;
        //            value.NumberOfSheet = 1;
        //            value.GradeCode = QRDetails.GradeCode;

        //            QRDetails.ProductId = value.ToProductId;
        //            if(value.FromProductId == value.ToProductId)
        //            {
        //                return Ok(new { StatusCode = 201, message = "Something went wrong" });
        //            }
        //        }
        //        _context.ProductBrandChange.Add(value);
        //        _context.SaveChanges();
        //        return Ok(new { StatusCode = 200, message = "Brand Change Successfully!" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(new { StatusCode = 500, message = "API failed to get record from server. Try again." });
        //    }
        //}

        [HttpPost]
        [Route("PostBrandChangeByQR")]
        public IActionResult PostBrandChangeByQR([FromBody] ProductBrandChange value)
        {
            try
            {
                // Generate new ID for the brand change entry
                long productBrandChangeId = GetNewProductBrandChangeId();
                value.ProductBrandChangeId = productBrandChangeId;

                // Check QR validity and prevent duplicate brand change for same QR
                if (value.FromProductId == 0 && value.QRCode != "-")
                {
                    var qrDetails = _context.ProductOpStockDetails
                        .FirstOrDefault(x => x.QRCode == value.QRCode);

                    if (qrDetails == null)
                        return Ok(new { StatusCode = 201, message = "Invalid QR!" });

                    var existingChange = _context.ProductBrandChange
                        .FirstOrDefault(x => x.QRCode == value.QRCode);

                    if (existingChange != null)
                        return Ok(new { StatusCode = 201, message = "QR already scanned!" });

                    value.FromProductId = qrDetails.ProductId;
                    value.NumberOfSheet = 1;
                    value.GradeCode = qrDetails.GradeCode;

                    // Prevent changing brand to the same product
                    if (value.FromProductId == value.ToProductId)
                        return Ok(new { StatusCode = 201, message = "Cannot change to the same product!" });

                    // Update the QR mapping to new product ID
                    qrDetails.ProductId = value.ToProductId;
                }

                _context.ProductBrandChange.Add(value);
                _context.SaveChanges();

                return Ok(new { StatusCode = 200, message = "Brand change successful!" });
            }
            catch (Exception)
            {
                return Ok(new { StatusCode = 500, message = "API failed to process request. Please try again." });
            }
        }

        [HttpGet]
        [Route("GetProductCodesByBrand/{brandid}")]
        public IActionResult GetProductCodesByBrand(long brandid)
        {
            try
            {
                var productCodes = _context.ProductDetails
                    .Where(c => c.BrandId == brandid)
                    .Select(c => new { Id = c.FitemId, value = c.Code })
                    .ToList();

                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", error = ex.Message });
            }
        }
    }
}