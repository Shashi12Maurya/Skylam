using ERP.Business;
using ERP.Business.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Domain.Entities;
using ERP.Web.Areas.Costing.Models;
using ERP.Web.Areas.Product.Models;

namespace ERP.Web
{
    [AuthLogin]
    [Area("UnitWisePriceSetup")]
    public class UnitWisePriceSetupController : Controller
    {
        IHostingEnvironment _env;
        IUnitWisePriceSetupContract _icontract;
        UnitWisePriceSetupModel model = new UnitWisePriceSetupModel();
        public UnitWisePriceSetupController(IHostingEnvironment env, IUnitWisePriceSetupContract contract)
        {
            _env = env;
            _icontract = contract;
        }
        [HttpGet]
        public async Task<IActionResult> CreateUnitWisePriceSetup()
        {
            try
            {
                long subcatid = 0;
                var subCategories = await _icontract.GetProSubCategoryList(subcatid);
                var unitLocations = await _icontract.GetUnitLocationList();
                var allSubCategories = await _icontract.GetAllProSubCategoryList();

                // Get existing prices
                var savedPrices = await _icontract.GetLatestUnitWisePrices(); 
                // This should return List<PriceInputModel> or similar model with SubCategoryId, UnitLocationId, Price, etc.

                var prices = new List<PriceInputModel>();

                foreach (var sub in subCategories)
                {
                    foreach (var unit in unitLocations)
                    {
                        var existing = savedPrices.FirstOrDefault(x => 
                            x.SubCategoryId == sub.ProductSubCategoryID &&
                            x.UnitLocationId == unit.UnitLocationId);

                        prices.Add(new PriceInputModel
                        {
                            SubCategoryId = sub.ProductSubCategoryID,
                            UnitLocationId = unit.UnitLocationId,
                            Price = existing?.Price  // show saved or 0
                        });
                    }
                }

                var model = new UnitWisePriceSetupModel
                {
                    SubCategories = subCategories,
                    UnitLocations = unitLocations,
                    ProductSubCategoryList = Helper.ConvertObjectToSelectList(allSubCategories),
                    EffectedDate = DateTime.Now.Date,
                    Prices = prices,
                    ProductCategoryList = Helper.ConvertObjectToSelectList(_icontract.GetProCategoryList().Result)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                // Ideally log the exception
                return Json($"Error loading Create view: {ex.Message}");
            }
        }

        public IActionResult _CreateUnitWisePriceSetup(long subcatid)
        {
            var model = new UnitWisePriceSetupModel
            {
                SubCategories = _icontract.GetProSubCategoryList(subcatid).Result,
                UnitLocations = _icontract.GetUnitLocationList().Result,
                Prices = new List<PriceInputModel>()
            };
            return PartialView("_CreateUnitWisePriceSetup", model);
        }

        [HttpPost("SaveMatrix")]
        public IActionResult SaveMatrix([FromBody] List<UnitWisePriceSaveModel> values)
        {
            if (values == null || values.Count == 0)
            {
                return BadRequest("No valid prices submitted.");
            }

            List<UnitWisePriceSetup> _lstUnitWisePriceSetup = new List<UnitWisePriceSetup>();
            foreach (var onerecord in values)
            {
                foreach (var priceEntry in onerecord.Prices)
                {
                    var entity = new UnitWisePriceSetup
                    {
                        SubCategoryId = priceEntry.SubCategoryId,
                        UnitLocationId = priceEntry.UnitLocationId,
                        Price = priceEntry.Price ?? 0,
                        UserId = HttpContext.Session.GetInt32("userid").Value,
                        EffectedDate = onerecord.EffectedDate
                    };
                    _lstUnitWisePriceSetup.Add(entity);
                }
            }

            _icontract.SaveUnitWisePrices(_lstUnitWisePriceSetup);
            return Ok(new { message = "Prices saved successfully!" });
        }
        [HttpGet]
        public JsonResult GetSubCategoryList(long catid)
        {
            try
            {
                return Json(_icontract.GetProSubCategoryList(catid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSubCategoryList " + ex.Message);
            }
        }
    }
}
