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

namespace ERP.Web
{
    [AuthLogin]
    [Area("BuyerWisePriceSetup")]
    public class BuyerWisePriceSetupController : Controller
    {
        IHostingEnvironment _env;
        IBuyerWisePriceSetupContract _icontract;
        BuyerWisePriceSetupModel model = new BuyerWisePriceSetupModel();
        public BuyerWisePriceSetupController(IHostingEnvironment env, IBuyerWisePriceSetupContract contract)
        {
            _env = env;
            _icontract = contract;
        }
        [HttpGet]
        public IActionResult CreateBuyerWisePriceSetup()
        {
            try
            {
                model.UnitLocationList = Helper.ConvertObjectToSelectList(_icontract.GetUnitLocationList().Result);
                model.BuyerList = Helper.ConvertObjectToSelectList(_icontract.GetBuyerList().Result);
                model.EffectiveDate = DateTime.Now.Date;
                return View(model);
            }
            catch (Exception ex)
            {
                // Ideally log the exception
                return Json($"Error loading Create view: {ex.Message}");
            }
        }

        //public IActionResult _CreateBuyerWisePriceSetup(int UnitId,long BuyerId)
        //{
        //    var model = new BuyerWisePriceSetupModel
        //    {
        //        ViewUnitWisePriceSetup = _icontract.GetLatestUnitWisePrices(UnitId,BuyerId).Result,
        //        Prices = new List<BuyerWisePriceInputModel>()
        //    };
        //    return PartialView("_CreateBuyerWisePriceSetup", model);
        //}

        public IActionResult _CreateBuyerWisePriceSetup(int UnitId, long BuyerId)
        {
            if (UnitId <= 0)
            {
                // Do not allow loading without unit
                return PartialView("_CreateBuyerWisePriceSetup", new BuyerWisePriceSetupModel
                {
                    ViewUnitWiseWithBuyerWisePrices = new List<ViewUnitWiseWithBuyerWisePrices>(),
                    Prices = new List<BuyerWisePriceInputModel>()
                });
            }
            // Get unit + buyer filtered prices from API
            var filteredData = _icontract.GetLatestUnitWisePrices(UnitId, BuyerId).Result;

            var model = new BuyerWisePriceSetupModel
            {
                ViewUnitWiseWithBuyerWisePrices = filteredData,
                Prices = new List<BuyerWisePriceInputModel>()
            };

            return PartialView("_CreateBuyerWisePriceSetup", model);
        }




        [HttpPost]
        public async Task<IActionResult> PostBuyerWisePriceSetup([FromBody] List<BuyerWisePriceSetup> model)
        {
            try
            {
                if (model == null || !model.Any())
                    return BadRequest("No data provided.");

                int UserId = HttpContext.Session.GetInt32("userid").Value;
                foreach (var item in model)
                {
                    item.UserId = UserId;
                }

                var result = await _icontract.SaveBuyerWisePrices(model);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while saving buyer-wise prices.", error = ex.Message });
            }
        }


    }
}
