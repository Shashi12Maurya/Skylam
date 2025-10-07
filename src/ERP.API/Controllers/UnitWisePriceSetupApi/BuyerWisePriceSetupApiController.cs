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
    public class BuyerWisePriceSetupApiController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
         
        public BuyerWisePriceSetupApiController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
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
        [Route("GetBuyerList")]
        public IActionResult GetBuyerList()
        {
            try
            {
                object buyer;
                buyer = _context.ViewBuyerDetails.Where(x=>x.IsApproved == 1)
                                        .OrderBy(c => c.BuyerName)
                                        .Select(x => new { Id = x.BuyerId, Value = x.BuyerName + " - " + x.BuyerCityName }).ToList();
                return Ok(buyer);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //[HttpGet("GetLatestUnitWisePrices/{unitid}")]
        //public async Task<IActionResult> GetLatestUnitWisePrices(int unitid)
        //{
        //    var data = await _context.ViewUnitWisePriceSetup.Where(x=>x.UnitLocationId == unitid).ToListAsync();
        //    return Ok(data);
        //}
        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        //public async Task<IActionResult> GetLatestUnitWisePrices(int unitid, long buyerid)
        //{
        //    var data = await _context.ViewUnitWiseWithBuyerWisePrices.ToListAsync();

        //    List<ViewUnitWiseWithBuyerWisePrices> filteredData;

        //    if (unitid > 0)
        //    {
        //        filteredData = data
        //            .Where(x => x.UnitLocationId == unitid)
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g => g.First())
        //            .ToList();
        //    }
        //    else if (buyerid > 0)
        //    {
        //        filteredData = data
        //            .Where(x => x.BuyerId == buyerid)
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g => g.First())
        //            .ToList();
        //    }
        //    else
        //    {
        //        filteredData = data
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g => g.First())
        //            .ToList();
        //    }

        //    return Ok(filteredData);
        //}
        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        //public async Task<IActionResult> GetLatestUnitWisePrices(int unitid, long buyerid)
        //{
        //    if (unitid <= 0)
        //        return Ok(new List<ViewUnitWiseWithBuyerWisePrices>());

        //    var allData = await _context.ViewUnitWiseWithBuyerWisePrices
        //        .Where(x => x.UnitLocationId == unitid)
        //        .ToListAsync();

        //    var result = allData
        //        .GroupBy(x => x.ProductSubCategoryID)
        //        .Select(g =>
        //        {
        //            var unitEntry = g.FirstOrDefault(); // default unit entry
        //            var buyerEntry = g.FirstOrDefault(x => x.BuyerId == buyerid); // buyer-specific override

        //            if (buyerid > 0 && buyerEntry != null)
        //            {
        //                // Clone unitEntry and override only buyer-specific fields
        //                unitEntry.BuyerId = buyerEntry.BuyerId;
        //                unitEntry.BuyerPrice = buyerEntry.BuyerPrice;
        //                unitEntry.BuyerName = buyerEntry.BuyerName;
        //                unitEntry.BuyerEffectiveFrom = buyerEntry.BuyerEffectiveFrom;
        //            }
        //            return unitEntry;
        //        })
        //        .ToList();

        //    return Ok(result);
        //}
        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        //public IActionResult GetLatestUnitWisePrices(int unitid, long buyerid)
        //{
        //    if (unitid <= 0)
        //        return Ok(new List<object>());

        //    // Fetch data for that unit only
        //    var data = _context.ViewUnitWiseWithBuyerWisePrices
        //        .Where(x => x.UnitLocationId == unitid)
        //        .ToList();

        //    if (buyerid == null)
        //    {
        //        // Case 1: Unit only, show all unique subcategory prices
        //        var result = data
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g =>
        //            {
        //                // Try to get buyer-specific price first
        //                var buyerEntry = g.FirstOrDefault(x => x.BuyerId != null);
        //                var defaultEntry = g.FirstOrDefault(x => x.BuyerId == 0);

        //                return new
        //                {
        //                    ProductSubCategoryID = g.Key,
        //                    UnitLocationId = defaultEntry?.UnitLocationId ?? buyerEntry?.UnitLocationId,
        //                    Price = buyerEntry?.DefaultPrice ?? defaultEntry?.DefaultPrice,
        //                    BuyerId = buyerEntry?.BuyerId
        //                };
        //            }).ToList();

        //        return Ok(result);
        //    }
        //    else
        //    {
        //        // Case 2: Unit + Buyer, show only buyer-specific prices
        //        var result = data
        //            .Where(x => x.BuyerId == buyerid)
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g => g.First())
        //            .ToList();

        //        return Ok(result);
        //    }
        //}

        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid?}")]
        //public IActionResult GetLatestUnitWisePrices(int unitid, long? buyerid = null)
        //{
        //    if (unitid <= 0)
        //        return Ok(new List<object>());

        //    var data = _context.ViewUnitWiseWithBuyerWisePrices
        //        .Where(x => x.UnitLocationId == unitid)
        //        .ToList();

        //    if (buyerid == null)
        //    {
        //        // Case 1: Unit only - get all unique subcategories (only default prices)
        //        var result = data
        //            .Where(x => x.BuyerId == null || x.BuyerId == 0) // Only default prices
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g =>
        //            {
        //                var defaultEntry = g.First();

        //                return new
        //                {
        //                    ProductSubCategoryID = g.Key,
        //                    UnitLocationId = defaultEntry.UnitLocationId,
        //                    Price = defaultEntry.DefaultPrice,
        //                    BuyerId = defaultEntry.BuyerId
        //                };
        //            }).ToList();

        //        return Ok(result);
        //    }
        //    else
        //    {
        //        // Case 2: Unit + Buyer - show only buyer-specific records
        //        var result = data
        //            .Where(x => x.BuyerId == buyerid)
        //            .GroupBy(x => x.ProductSubCategoryID)
        //            .Select(g => g.First())
        //            .ToList();

        //        return Ok(result);
        //    }
        //}
        [HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        public IActionResult GetLatestUnitWisePrices(int unitid, int buyerid)
        {
            // If no buyer selected (buyerid = 0), return all unit prices
            if (buyerid == 0)
            {
                var unitPrices = _context.ViewUnitWiseWithBuyerWisePrices
                    .Where(x => x.UnitLocationId == unitid)
                    .Select(x => new
                    {
                        x.ProductSubCategoryID,
                        x.ProductSubCategoryName,
                        x.UnitLocationId,
                        DefaultPrice = x.DefaultPrice,
                        BuyerId = x.BuyerId > 0? x.BuyerId :0,
                        BuyerPrice = x.BuyerPrice > 0 ? x.BuyerPrice : 0.0,
                        OldPrice = x.OldPrice > 0 ? x.OldPrice : 0.0,
                        //DiscountPrice = x.DiscountPrice > 0 ? x.DiscountPrice : 0.0
                    })
                    .ToList();

                return Ok(unitPrices);
            }

            // Buyer is selected (buyerid != 0), check if buyer prices exist
            var buyerPrices = _context.ViewUnitWiseWithBuyerWisePrices
                .Where(x => x.UnitLocationId == unitid && x.BuyerId == buyerid)
                .Select(x => new
                {
                    x.ProductSubCategoryID,
                    x.ProductSubCategoryName,
                    x.UnitLocationId,
                    DefaultPrice = x.DefaultPrice,
                    x.BuyerId,
                    BuyerPrice = x.BuyerPrice,
                    OldPrice = x.OldPrice
                })
                .ToList();

            // If buyer prices found → return only those
            if (buyerPrices.Any())
            {
                return Ok(buyerPrices);
            }

            // Fallback: Buyer prices not found → return all unit prices
            var fallbackUnitPrices = _context.ViewUnitWiseWithBuyerWisePrices
                .Where(x => x.UnitLocationId == unitid && x.BuyerId == 0)
                .Select(x => new
                {
                    x.ProductSubCategoryID,
                    x.ProductSubCategoryName,
                    x.UnitLocationId,
                    DefaultPrice = x.DefaultPrice,
                    BuyerId = x.BuyerId > 0 ? x.BuyerId : 0,
                    BuyerPrice = x.BuyerPrice > 0 ? x.BuyerPrice : 0.0,
                    OldPrice = x.OldPrice > 0 ? x.OldPrice : 0.0
                })
                .ToList();

            return Ok(fallbackUnitPrices);
        }





        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        //public async Task<IActionResult> GetLatestUnitWisePrices(int unitid, long buyerid)
        //{
        //    if (unitid <= 0)
        //        return Ok(new List<ViewUnitWiseWithBuyerWisePrices>());

        //    var allData = await _context.ViewUnitWiseWithBuyerWisePrices
        //        .Where(x => x.UnitLocationId == unitid)
        //        .ToListAsync();

        //    var result = allData
        //        .GroupBy(x => x.ProductSubCategoryID)
        //        .Select(g =>
        //        {
        //            var buyerEntry = g.FirstOrDefault(x => x.BuyerId == buyerid);
        //            //var defaultEntry = g.FirstOrDefault(x => x.BuyerId == null || x.BuyerId == 0); // fallback

        //            var entryToReturn = new ViewUnitWiseWithBuyerWisePrices();

        //            if (buyerEntry != null)
        //            {
        //                // Return buyer-specific price
        //                entryToReturn = buyerEntry;
        //            }
        //            //else if (defaultEntry != null)
        //            //{
        //            //    // Return default unit-wise price
        //            //    entryToReturn = defaultEntry;
        //            //}

        //            return entryToReturn;
        //        })
        //        .ToList();

        //    return Ok(result);
        //}
        //[HttpGet("GetLatestUnitWisePrices/{unitid}/{buyerid}")]
        //public async Task<IActionResult> GetLatestUnitWisePrices(int unitid, long buyerid)
        //{
        //    // No unit selected, return empty
        //    if (unitid <= 0)
        //        return Ok(new List<ViewUnitWiseWithBuyerWisePrices>());

        //    // Get all records for the selected unit
        //    var allData = await _context.ViewUnitWiseWithBuyerWisePrices
        //        .Where(x => x.UnitLocationId == unitid)
        //        .ToListAsync();

        //    var result = allData
        //        .GroupBy(x => x.ProductSubCategoryID)
        //        .Select(g =>
        //        {
        //            // If buyer is selected, try to get buyer-specific entry
        //            if (buyerid > 0)
        //            {
        //                var buyerEntry = g.FirstOrDefault(x => x.BuyerId == buyerid);
        //                if (buyerEntry != null)
        //                    return buyerEntry;
        //            }

        //            // Fallback: get default unit price (BuyerId = 0 or null)
        //            return g.FirstOrDefault(x => x.BuyerId == 0 || x.BuyerId == null);
        //        })
        //        .Where(x => x != null)
        //        .ToList();

        //    return Ok(result);
        //}


        [HttpPost]
        public IActionResult Post([FromBody] List<BuyerWisePriceSetup> prices)
        {
            try
            {
                long BuyerWisePriceSetupId = 0;
                var lastRecord = _context.BuyerWisePriceSetup.OrderBy(x => x.BuyerWisePriceSetupId).LastOrDefault();
                BuyerWisePriceSetupId = (lastRecord == null ? 0 : lastRecord.BuyerWisePriceSetupId) + 1;

                foreach (var price in prices)
                {
                    // Insert log
                    var log = new BuyerWisePriceSetupLog
                    {
                        UnitLocationId = price.UnitLocationId,
                        BuyerId = price.BuyerId,
                        SubCategoryId = price.SubCategoryId,
                        OldPrice = price.OldPrice,
                        NewPrice = price.NewPrice,
                        DefaultPrice = price.DefaultPrice,
                        EffectiveFrom = price.EffectiveFrom,
                        EntryDate = DateTime.Now,
                        UserId = price.UserId // Assuming UserId is temporarily passed in DTO or price
                    };
                    _context.BuyerWisePriceSetupLog.Add(log);

                    // Check if record exists
                    var existing = _context.BuyerWisePriceSetup.FirstOrDefault(x =>
                        x.UnitLocationId == price.UnitLocationId &&
                        x.BuyerId == price.BuyerId &&
                        x.SubCategoryId == price.SubCategoryId);

                    if (existing != null)
                    {
                        existing.OldPrice = existing.NewPrice;
                        existing.NewPrice = price.NewPrice;
                        existing.DefaultPrice = price.DefaultPrice;
                        existing.EffectiveFrom = price.EffectiveFrom;
                        _context.BuyerWisePriceSetup.Update(existing);
                    }
                    else
                    {
                        price.BuyerWisePriceSetupId = BuyerWisePriceSetupId;
                        _context.BuyerWisePriceSetup.Add(price);
                    }

                    _context.SaveChanges();
                    BuyerWisePriceSetupId++;
                }

                return Ok("Buyer-wise prices saved successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while saving buyer-wise prices.",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetProSubCategoryList")]
        public IActionResult GetProSubCategoryList()
        {
            try
            {
                object ProCategory;
                ProCategory = _context.ProductSubCategoryDetails.OrderBy(c => c.ProductSubCategoryName).ToList();
                return Ok(ProCategory);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
