using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class UnitWisePriceSetupApiController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public UnitWisePriceSetupApiController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetProSubCategoryList/{subcatid}")]
        public IActionResult GetProSubCategoryList(long subcatid)
        {
            try
            {
                object ProCategory;
                if (subcatid == 0)
                {
                    ProCategory = _context.ProductSubCategoryDetails.OrderBy(c => c.ProductSubCategoryName).ToList();
                }
                else
                {
                    ProCategory = _context.ProductSubCategoryDetails
                        .Where(c => c.ProductSubCategoryID == subcatid)
                        .OrderBy(c => c.ProductSubCategoryName)
                        .ToList();
                }                
                return Ok(ProCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetUnitLocationList")]
        public IActionResult GetUnitLocationList()
        {
            try
            {
                object ProCategory;
                ProCategory = _context.FactoryUnitLocation.OrderBy(c => c.UnitLocationId).ToList();
                return Ok(ProCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetAllProSubCategoryList")]
        public IActionResult GetAllProSubCategoryList()
        {
            try
            {
                object ProCategory;
                ProCategory = _context.ProductSubCategoryDetails
                                    .OrderBy(c => c.ProductSubCategoryName)
                                    .Select(x => new { Id = x.ProductSubCategoryID, Value = x.ProductSubCategoryName }).ToList();
                return Ok(ProCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet("GetLatestUnitWisePrices")]
        public async Task<IActionResult> GetLatestUnitWisePrices()
        {
            var data = await _context.ViewUnitWisePriceSetup.ToListAsync();
            return Ok(data);
        }
        [HttpPost]
        public IActionResult Post([FromBody] List<UnitWisePriceSetup> prices)
        {
            try
            {
                long UnitWisePriceSetupId = 0;
                var record = _context.UnitWisePriceSetup.OrderBy(x => x.UnitWisePriceSetupId).LastOrDefault();
                UnitWisePriceSetupId = (record == null ? 0 : record.UnitWisePriceSetupId) + 1;

                foreach (var price in prices)
                {
                    // Log every change
                    var log = new UnitWisePriceSetupLog
                    {
                        SubCategoryId = price.SubCategoryId,
                        UnitLocationId = price.UnitLocationId,
                        Price = price.Price,
                        EffectedDate = price.EffectedDate,
                        EntryDate =DateTime.Now,
                        UserId = price.UserId // or current user
                    };
                    _context.UnitWisePriceSetupLog.Add(log);

                    // Check if it exists in main table
                    var existing = _context.UnitWisePriceSetup.FirstOrDefault(x => x.SubCategoryId == price.SubCategoryId && x.UnitLocationId == price.UnitLocationId);

                    if (existing != null)
                    {
                        existing.Price = price.Price;
                        existing.EffectedDate = price.EffectedDate;
                        _context.UnitWisePriceSetup.Update(existing);
                    }
                    else
                    {
                        price.UnitWisePriceSetupId = UnitWisePriceSetupId;                   
                        _context.UnitWisePriceSetup.Add(price);
                        
                    }
                    _context.SaveChanges();
                    UnitWisePriceSetupId++;
                }
                
                return Ok("Prices saved successfully!");
            }
            catch (Exception ex)
            {
                // Log or throw as needed
                return StatusCode(500, new { message = "An error occurred while saving prices.", error = ex.Message });
            }
        }


    }
}
