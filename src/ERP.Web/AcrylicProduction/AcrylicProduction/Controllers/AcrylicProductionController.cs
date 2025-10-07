using CrystalDecisions.CrystalReports.Engine;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.AcrylicProduction.Models;

//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.AcrylicProduction.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Linq;

namespace ERP.Web.Areas.AcrylicProduction.Controllers
{
    [AuthLogin]
    [Area("AcrylicProduction")]
    public class AcrylicProductionController : Controller
    {
        AcrylicProductionModel _pvcProductionModel = new AcrylicProductionModel();
        IHostingEnvironment _env;
        IAcrylicProductionContract _ipvcProductionContract;
       
        public AcrylicProductionController(IHostingEnvironment env, IAcrylicProductionContract folder)
        {
            _env = env;
            _ipvcProductionContract = folder;           
        }

        public ActionResult CreateAcrylicProduction()
        {
            try
            {
                AcrylicProductionModel _pvcProductionModel = new AcrylicProductionModel();
                _pvcProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ipvcProductionContract.GetProductForFolder().Result);
                _pvcProductionModel.RackNoList = Helper.ConvertObjectToSelectList(_ipvcProductionContract.GetRackList(0).Result);
                _pvcProductionModel.AcrylicProductionDate = DateTime.Now.Date;    
                return View(_pvcProductionModel);
            }
            catch (Exception ex)
            {
                return Json("CreatePVCProduction" + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult Save([FromBody] AcrylicProductionModel _pvcPModel)
        {
            try
            {
                string result = string.Empty;

                if (ModelState.IsValid)
                {
                    TblAcrylicProduction _oPVCProduction = new TblAcrylicProduction
                    {
                        SessionYear = Helper.Create_Session(),
                        UserId = HttpContext.Session.GetInt32("userid") ?? 0,
                        EntryDate = DateTime.Now,
                        ProductId = _pvcPModel.ProductId,
                        NOOfSheets = _pvcPModel.NOOfSheets,
                        RackID = _pvcPModel.RackID,
                        Remark = _pvcPModel.Remark,
                        AcrylicProductionId = _ipvcProductionContract.GetNewAcrylicProductionId().Result,
                        AcrylicProductionDate = _pvcPModel.AcrylicProductionDate
                    };

                    result = _ipvcProductionContract.Post(_oPVCProduction).Result;

                    ModelState.Clear();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }

        public ActionResult AcrylicProductionList()
        {
            try
            {
                _pvcProductionModel = new AcrylicProductionModel();
                _pvcProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ipvcProductionContract.GetProductForFolder().Result);
               _pvcProductionModel.RackNoList = Helper.ConvertObjectToSelectList(_ipvcProductionContract.GetRackList(0).Result);
                _pvcProductionModel.DateFrom = DateTime.Now;
                _pvcProductionModel.DateTo = DateTime.Now;
                return View(_pvcProductionModel);
            }
            catch (Exception ex)
            {
                return Json("PVCProductionList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult ProductionLoadData(AcrylicProductionSearch _osearch)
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

                var result = _ipvcProductionContract.ProductionLoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        //public ActionResult FolderStockList()
        //{
        //    try
        //    {               
        //        _folderProductionModel = new FolderProductionModel();
        //        _folderProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetProductForFolder().Result);      
        //        _folderProductionModel.DateFrom = DateTime.Now;
        //        _folderProductionModel.DateTo = DateTime.Now;                
        //        return View(_folderProductionModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("FolderStockList" + ex.Message);
        //    }
        //}
        //[HttpPost]
        //public ActionResult LoadData(FolderPromotionalSearch _osearch)
        //{
        //    AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
        //    try
        //    {
        //        _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
        //        _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
        //        _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
        //        _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
        //        _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        //        _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
        //        var result = _ifolderProductionContract.LoadData(_osearch).Result;
        //        return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(" " + ex.Message);
        //    }
        //}

    }
}
