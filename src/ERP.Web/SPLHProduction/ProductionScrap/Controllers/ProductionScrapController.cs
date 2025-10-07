using CrystalDecisions.CrystalReports.Engine;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.ProductionScrap.Models;
using ERP.Web.Areas.ScrapProcess.Models;
using ERP.Web.Areas.SPLHPRDPlan.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.Product.Controllers
{
    [AuthLogin]
    [Area("ProductionScrap")]
    public class ProductionScrapController : Controller
    {
        ProductionScrapModel _productionScrapModel = new ProductionScrapModel();
        IHostingEnvironment _env;
        IProductionScrapContract _iproductionScrap;
       
        public ProductionScrapController(IHostingEnvironment env, IProductionScrapContract folder)
        {
            _env = env;
            _iproductionScrap = folder;           
        }

        public ActionResult CreateProductionScrap()
        {
            try
            {
                ProductionScrapModel _productionScrapModel = new ProductionScrapModel();
                _productionScrapModel.RMList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetRMScrapList().Result);
                _productionScrapModel.ShiftList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetShiftList().Result);
                _productionScrapModel.PressList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetPressList().Result);
                _productionScrapModel.ProductionScrapDate = DateTime.Now.Date;
                _productionScrapModel.EntryDate = DateTime.Now.Date;
                return View(_productionScrapModel);
            }
            catch (Exception ex)
            {
                return Json("CreateProductionScrap" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] ProductionScrapModel PSM)
        {
            try
            {

                TblProductionScrap _oTblProductionScrap = new TblProductionScrap();
                string result = string.Empty;

                if (ModelState.IsValid)
                {
                    if (PSM.EditMode == 1)
                    {
                        _oTblProductionScrap.ProductionScrapId = PSM.ProductionScrapId;
                    }
                    else
                    {
                        _oTblProductionScrap.ProductionScrapId = _iproductionScrap.GetNewProductionScrapId().Result;
                    }

                    _oTblProductionScrap.SessionYear = Helper.Create_Session();
                    _oTblProductionScrap.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oTblProductionScrap.EntryDate = DateTime.Now;
                    _oTblProductionScrap.RItem_ID = PSM.RItem_ID;
                    _oTblProductionScrap.ShiftId = PSM.ShiftId;
                    _oTblProductionScrap.Weight = PSM.Weight;
                    _oTblProductionScrap.Remark = PSM.Remark;
                    _oTblProductionScrap.ProductionScrapDate = PSM.ProductionScrapDate;
                    _oTblProductionScrap.PressMasterId = PSM.PressMasterId;
                    if (PSM.EditMode == 1)
                    {
                        result = _iproductionScrap.Put(_oTblProductionScrap).Result;
                    }
                    else
                    {

                        result = _iproductionScrap.Post(_oTblProductionScrap).Result;
                    }
                    ModelState.Clear();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                // Return error message in the response
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }
        public ActionResult ProductionScrapList()
        {
            try
            {
                ProductionScrapModel _productionScrapModel = new ProductionScrapModel();
                _productionScrapModel.RMList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetRMScrapList().Result);
                _productionScrapModel.PressList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetPressList().Result);
                _productionScrapModel.ShiftList = Helper.ConvertObjectToSelectList(_iproductionScrap.GetShiftList().Result);
                _productionScrapModel.DateTo = DateTime.Now.Date;
                _productionScrapModel.DateFrom = DateTime.Now.Date;
                return View(_productionScrapModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(ScrapProcessSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iproductionScrap.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult Delete(long id)
        {
            try
            {
                var result = _iproductionScrap.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        public async Task<ActionResult> EditProductionScrap(long id)
        {
            try
            {
                var model = new ProductionScrapModel
                {
                    EditMode = 1,
                    RMList = Helper.ConvertObjectToSelectList(await _iproductionScrap.GetRMScrapList()),
                    ShiftList = Helper.ConvertObjectToSelectList(await _iproductionScrap.GetShiftList()),
                    PressList = Helper.ConvertObjectToSelectList(await _iproductionScrap.GetPressList())
                };

                var scrapDetails = await _iproductionScrap.GetProductionScrap(id);

                if (scrapDetails == null)
                {
                    return Ok("Production scrap entry not found.");
                }

                model.UserId = scrapDetails.UserId;
                model.SessionYear = scrapDetails.SessionYear;
                model.ProductionScrapId = scrapDetails.ProductionScrapId;
                model.ShiftId = scrapDetails.ShiftId;
                model.ShiftName = scrapDetails.ShiftName;
                model.Name = scrapDetails.Name;
                model.Code = scrapDetails.Code;
                model.RItem_ID = scrapDetails.RItem_ID;
                model.Weight = scrapDetails.Weight;
                model.EntryDate = scrapDetails.EntryDate;
                model.UserName = scrapDetails.UserName;
                model.Remark = scrapDetails.Remark;
                model.ProductionScrapDate = scrapDetails.ProductionScrapDate;
                model.PressMasterId = scrapDetails.PressMasterId;
                model.PressName = scrapDetails.PressName;
                return View("CreateProductionScrap",model);
            }
            catch (Exception ex)
            {
                // Log the exception properly here (not shown)
                ViewBag.ErrorMessage = "An error occurred while editing the production scrap: " + ex.Message;
                return View("Error"); // Show an error view instead of returning JSON
            }
        }

    }
}
